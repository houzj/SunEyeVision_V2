
/* WARNING: Removing unreachable block (ram,0x00018014a21e) */
/* WARNING: Removing unreachable block (ram,0x00018014a2a0) */

ulonglong FUN_18014a120(undefined8 param_1,ulonglong *param_2)

{
  uint uVar1;
  ulonglong uVar2;
  char *local_res10;
  char *local_res18 [2];
  undefined **local_78 [3];
  undefined **local_60 [3];
  undefined8 local_48;
  undefined **local_40 [3];
  undefined **local_28 [4];
  
  local_48 = 0xfffffffffffffffe;
  uVar1 = (uint)param_2[2] - 2;
  if (uVar1 < 0xc) {
    switch((uint)param_2[2]) {
    case 2:
      uVar2 = FUN_180016640((ulonglong)(&switchD_18014a159::switchdataD_18014a2c0)[(int)uVar1] +
                            0x180000000,(uint)*param_2);
      break;
    case 3:
      uVar2 = (ulonglong)(uint)*param_2;
      break;
    case 4:
      uVar2 = FUN_1800166e0((ulonglong)(&switchD_18014a159::switchdataD_18014a2c0)[(int)uVar1] +
                            0x180000000,*param_2);
      break;
    case 5:
      uVar2 = *param_2;
      break;
    case 6:
      uVar2 = FUN_180016780();
      break;
    case 7:
      uVar2 = FUN_18014a090();
      break;
    case 8:
      uVar2 = FUN_180016810();
      break;
    case 9:
      uVar2 = FUN_180016810();
      break;
    case 10:
      uVar2 = FUN_1800168a0();
      break;
    case 0xb:
      local_res10 = "width is not integer";
      std::exception::exception((exception *)local_60,&local_res10);
      local_60[0] = fmt::v5::format_error::vftable;
      std::exception::exception((exception *)local_40,(exception *)local_60);
      local_40[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_40,(ThrowInfo *)&DAT_1802a03a0);
    case 0xc:
      uVar2 = FUN_1800168a0();
      break;
    case 0xd:
      local_res18[0] = "width is not integer";
      std::exception::exception((exception *)local_78,local_res18);
      local_78[0] = fmt::v5::format_error::vftable;
      std::exception::exception((exception *)local_28,(exception *)local_78);
      local_28[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_28,(ThrowInfo *)&DAT_1802a03a0);
    }
  }
  else {
    uVar2 = FUN_180016780();
  }
  return uVar2;
}

