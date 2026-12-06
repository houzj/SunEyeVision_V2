
/* WARNING: Removing unreachable block (ram,0x000180015f4f) */

uint FUN_180015e80(undefined8 *param_1,char *param_2)

{
  char *pcVar1;
  uint uVar2;
  char *local_res8;
  undefined **local_40 [3];
  undefined **local_28 [4];
  
  if (*(char *)*param_1 == '0') {
    *param_1 = (char *)*param_1 + 1;
    uVar2 = 0;
  }
  else {
    uVar2 = 0;
    do {
      if (0xccccccc < uVar2) goto LAB_180015eec;
      uVar2 = (int)*(char *)*param_1 + (uVar2 * 5 + -0x18) * 2;
      pcVar1 = (char *)*param_1 + 1;
      *param_1 = pcVar1;
    } while ((pcVar1 != param_2) && ((byte)(*pcVar1 - 0x30U) < 10));
    if (0x7fffffff < uVar2) {
LAB_180015eec:
      local_res8 = "number is too big";
      std::exception::exception((exception *)local_40,&local_res8);
      local_40[0] = fmt::v5::format_error::vftable;
      std::exception::exception((exception *)local_28,(exception *)local_40);
      local_28[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_28,(ThrowInfo *)&DAT_1802a03a0);
    }
  }
  return uVar2;
}

