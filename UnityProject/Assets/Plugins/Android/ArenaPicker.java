package local.tramio.game;

import android.app.Activity;
import android.app.Fragment;
import android.content.Intent;
import android.net.Uri;
import android.os.Bundle;
import com.unity3d.player.UnityPlayer;
import java.io.File;
import java.io.FileOutputStream;
import java.io.InputStream;

/** Local, one-shot document picker; no broad storage permission or retained URI grant. */
public final class ArenaPicker extends Fragment {
    private static final String TAG = "TramIO.ArenaPicker";
    private static final int REQUEST = 4137;
    private static final int LIMIT = 4 * 1024 * 1024;
    public static void open(Activity activity, String target) {
        activity.runOnUiThread(() -> {
            try {
                if (activity.getFragmentManager().findFragmentByTag(TAG) != null) {
                    UnityPlayer.UnitySendMessage(target, "OnArenaPngResult", "ERROR"); return;
                }
                ArenaPicker picker = new ArenaPicker(); Bundle args = new Bundle();
                args.putString("target", target); picker.setArguments(args);
                activity.getFragmentManager().beginTransaction().add(picker, TAG).commit();
            } catch (RuntimeException e) { UnityPlayer.UnitySendMessage(target, "OnArenaPngResult", "ERROR"); }
        });
    }
    @Override public void onCreate(Bundle state) {
        super.onCreate(state);
        if (state != null) return;
        try {
            Intent intent = new Intent(Intent.ACTION_OPEN_DOCUMENT);
            intent.addCategory(Intent.CATEGORY_OPENABLE); intent.setType("image/png");
            intent.putExtra(Intent.EXTRA_LOCAL_ONLY, true);
            startActivityForResult(intent, REQUEST);
        } catch (RuntimeException e) { finish("ERROR"); }
    }
    private void finish(String result) {
        String target = getArguments().getString("target");
        UnityPlayer.UnitySendMessage(target, "OnArenaPngResult", result);
        if (getFragmentManager() != null) getFragmentManager().beginTransaction().remove(this).commitAllowingStateLoss();
    }
    @Override public void onActivityResult(int request, int result, Intent data) {
        super.onActivityResult(request,result,data);
        if (request != REQUEST) return;
        if (result != Activity.RESULT_OK || data == null || data.getData() == null) { finish("CANCEL"); return; }
        Activity activity = getActivity(); Uri uri = data.getData();
        if (activity == null) { finish("ERROR"); return; }
        new Thread(() -> {
            File out = null; String status = "ERROR";
            try {
                out = File.createTempFile("tram-arena-", ".png", activity.getCacheDir());
                try (InputStream input = activity.getContentResolver().openInputStream(uri);
                     FileOutputStream output = new FileOutputStream(out)) {
                    if (input == null) throw new java.io.IOException("Missing document");
                    byte[] buffer = new byte[16384]; int total = 0, n;
                    while ((n = input.read(buffer)) != -1) {
                        if (n == 0) continue;
                        total += n; if (total > LIMIT) throw new java.io.IOException("Too large");
                        output.write(buffer,0,n);
                    }
                }
                status = "OK:" + out.getAbsolutePath();
            } catch (Exception e) { if (out != null) out.delete(); }
            final String message = status;
            activity.runOnUiThread(() -> finish(message));
        }, "TramIO-PNG").start();
    }
}
