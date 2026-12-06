
void FUN_1807578d0(undefined8 param_1,longlong param_2)

{
  if ((*(uint *)(param_2 + 0x58) & 1) != 0) {
    *(uint *)(param_2 + 0x58) = *(uint *)(param_2 + 0x58) & 0xfffffffe;
    __1__basic_ios__WU__char_traits__W_std___std__UEAA_XZ(*(longlong *)(param_2 + 0x40) + 0xb0);
  }
  return;
}

