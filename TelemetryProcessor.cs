using System;

namespace Lab1Part1
{
    public class TelemetryProcessor
    {
        const float CRITICAL_MULTIPLIER = 1.75f;
        const decimal GUILD_TAX_RATE = 0.08m;

        public void PrintSessionReport(
            string player_tag,
            int elapsed_seconds,
            int hits_landed,
            int shots_fired,
            float base_weapon_dmg,
            decimal gross_gold_earned)
        {
            // Time 
            int hours = elapsed_seconds / 3600;
            int minutes = elapsed_seconds % 3600 / 60;
            int seconds = elapsed_seconds % 60;
            
            double accuracy_pct = ((double)hits_landed / shots_fired) * 100;
            float crit_damage = base_weapon_dmg * CRITICAL_MULTIPLIER;
            decimal net_gold = gross_gold_earned - (gross_gold_earned * GUILD_TAX_RATE);
            bool is_mvp = accuracy_pct >= 70.0;

            //Print
            Console.WriteLine($"Player: {player_tag}");
            Console.WriteLine($"Session Duration: {hours}h {minutes}m {seconds}s");
            Console.WriteLine($"Accuracy: {accuracy_pct}%");
            Console.WriteLine($"Critical Hit Damage: {crit_damage}");
            Console.WriteLine($"Net Gold Earned: {net_gold}");
            Console.WriteLine($"MVP Eligible: {is_mvp}");
        }
    }
}