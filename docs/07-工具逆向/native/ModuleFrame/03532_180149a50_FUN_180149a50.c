
/* WARNING: Removing unreachable block (ram,0x000180149b26) */

uint FUN_180149a50(undefined8 *param_1,ushort *param_2)

{
  ushort *puVar1;
  uint uVar2;
  char *local_res8;
  undefined **local_40 [3];
  undefined **local_28 [4];
  
  if (*(short *)*param_1 == 0x30) {
    *param_1 = (short *)*param_1 + 1;
    uVar2 = 0;
  }
  else {
    uVar2 = 0;
    do {
      if (0xccccccc < uVar2) goto LAB_180149ac3;
      uVar2 = (uint)*(ushort *)*param_1 + (uVar2 * 5 + -0x18) * 2;
      puVar1 = (ushort *)*param_1 + 1;
      *param_1 = puVar1;
    } while ((puVar1 != param_2) && ((ushort)(*puVar1 - 0x30) < 10));
    if (0x7fffffff < uVar2) {
LAB_180149ac3:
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

