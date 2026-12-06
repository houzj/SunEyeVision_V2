
void FUN_180149b24(undefined8 param_1,longlong param_2)

{
  **(undefined8 **)(param_2 + 0x18) = *(undefined8 *)(param_2 + 0x10);
  *(undefined8 *)(*(longlong *)(param_2 + 0x10) + 8) = *(undefined8 *)(param_2 + 0x18);
  func_0x000180148488(*(undefined8 *)(param_2 + 0x58),*(undefined4 *)(param_2 + 0x80),
                      *(undefined4 *)(param_2 + 0xc4));
                    /* WARNING: Could not recover jumptable at 0x000180149b66. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(param_2 + 0x60))(param_2);
  return;
}

