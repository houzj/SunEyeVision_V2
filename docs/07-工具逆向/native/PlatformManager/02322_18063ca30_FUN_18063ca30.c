
void FUN_18063ca30(longlong param_1)

{
  if (0xf < *(ulonglong *)(param_1 + 0x30)) {
    __3_YAXPEAX_Z(*(undefined8 *)(param_1 + 0x18));
  }
  *(undefined8 *)(param_1 + 0x30) = 0xf;
  *(undefined8 *)(param_1 + 0x28) = 0;
  *(undefined1 *)(param_1 + 0x18) = 0;
                    /* WARNING: Could not recover jumptable at 0x00018063ca66. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __1exception_std__UEAA_XZ(param_1);
  return;
}

