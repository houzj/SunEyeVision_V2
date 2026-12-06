
/* WARNING: Removing unreachable block (ram,0x00018001ce04) */

undefined8 * FUN_18001cd70(undefined8 *param_1,undefined8 *param_2,undefined8 param_3)

{
  char cVar1;
  char *local_res20;
  undefined **local_50 [3];
  undefined **local_38 [4];
  
  if (((param_1[2] != 0) && (cVar1 = *(char *)(param_1[2] + 0x11), cVar1 != '\0')) && (cVar1 != 'p')
     ) {
    local_res20 = "invalid type specifier";
    std::exception::exception((exception *)local_50,&local_res20);
    local_50[0] = fmt::v5::format_error::vftable;
    std::exception::exception((exception *)local_38,(exception *)local_50);
    local_38[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_38,(ThrowInfo *)&DAT_1802a03a0);
  }
  FUN_18001ccc0(param_1,param_3);
  *param_2 = *param_1;
  return param_2;
}

