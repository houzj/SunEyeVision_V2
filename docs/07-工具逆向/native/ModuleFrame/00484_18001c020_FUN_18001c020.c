
/* WARNING: Removing unreachable block (ram,0x00018001c0d0) */

undefined8 *
FUN_18001c020(undefined8 *param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  char *local_res20;
  undefined **local_40 [3];
  undefined **local_28 [4];
  
  if (((param_1[2] == 0) || (cVar1 = *(char *)(param_1[2] + 0x11), cVar1 == '\0')) || (cVar1 == 's')
     ) {
    FUN_18001bef0(param_1,param_3,param_3,param_4,0xfffffffffffffffe);
  }
  else {
    if (cVar1 != 'p') {
      local_res20 = "invalid type specifier";
      std::exception::exception((exception *)local_40,&local_res20);
      local_40[0] = fmt::v5::format_error::vftable;
      std::exception::exception((exception *)local_28,(exception *)local_40);
      local_28[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_28,(ThrowInfo *)&DAT_1802a03a0);
    }
    FUN_18001ccc0(param_1,param_3);
  }
  *param_2 = *param_1;
  return param_2;
}

