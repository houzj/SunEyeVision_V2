
/* WARNING: Removing unreachable block (ram,0x00018001d389) */

void FUN_18001d320(undefined8 param_1,char *param_2)

{
  char *local_res10 [3];
  undefined **local_40 [3];
  undefined **local_28 [4];
  
  local_res10[0] = param_2;
  std::exception::exception((exception *)local_40,local_res10);
  local_40[0] = fmt::v5::format_error::vftable;
  std::exception::exception((exception *)local_28,(exception *)local_40);
  local_28[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_28,(ThrowInfo *)&DAT_1802a03a0);
}

