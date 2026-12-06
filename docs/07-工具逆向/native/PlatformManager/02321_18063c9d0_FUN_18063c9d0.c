
longlong FUN_18063c9d0(longlong param_1,uint param_2)

{
  if (0xf < *(ulonglong *)(param_1 + 0x30)) {
    __3_YAXPEAX_Z(*(undefined8 *)(param_1 + 0x18));
  }
  *(undefined8 *)(param_1 + 0x30) = 0xf;
  *(undefined8 *)(param_1 + 0x28) = 0;
  *(undefined1 *)(param_1 + 0x18) = 0;
  __1exception_std__UEAA_XZ(param_1);
  if ((param_2 & 1) != 0) {
    __3_YAXPEAX_Z(param_1);
  }
  return param_1;
}

