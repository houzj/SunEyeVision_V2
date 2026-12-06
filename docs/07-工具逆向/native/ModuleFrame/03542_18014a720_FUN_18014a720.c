
/* WARNING: Removing unreachable block (ram,0x00018014a814) */

short * FUN_18014a720(short *param_1,short *param_2,undefined8 *param_3)

{
  undefined4 uVar1;
  short *local_res8;
  undefined8 *local_58;
  char *local_50;
  undefined8 local_48;
  undefined **local_40 [3];
  undefined **local_28 [4];
  
  local_48 = 0xfffffffffffffffe;
  local_res8 = param_1;
  if ((ushort)(*param_1 - 0x30U) < 10) {
    uVar1 = FUN_180149a50(&local_res8,param_2);
    *(undefined4 *)*param_3 = uVar1;
  }
  else if (*param_1 == 0x7b) {
    local_res8 = param_1 + 1;
    if (((local_res8 == param_2) ||
        (local_58 = param_3, local_res8 = (short *)FUN_18014a4a0(local_res8,param_2,&local_58),
        local_res8 == param_2)) || (*local_res8 != 0x7d)) {
      local_50 = "invalid format string";
      std::exception::exception((exception *)local_40,&local_50);
      local_40[0] = fmt::v5::format_error::vftable;
      std::exception::exception((exception *)local_28,(exception *)local_40);
      local_28[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_28,(ThrowInfo *)&DAT_1802a03a0);
    }
    local_res8 = local_res8 + 1;
  }
  return local_res8;
}

