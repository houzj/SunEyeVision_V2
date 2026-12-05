
/* WARNING: Removing unreachable block (ram,0x000180017514) */

void FUN_1800174a0(undefined8 param_1,undefined1 param_2)

{
  char *local_res8;
  undefined1 local_res10;
  undefined **local_40 [3];
  undefined **local_28 [4];
  
  local_res8 = "precision is not integer";
  local_res10 = param_2;
  std::exception::exception((exception *)local_40,&local_res8);
  local_40[0] = fmt::v5::format_error::vftable;
  local_res10 = 1;
  std::exception::exception((exception *)local_28,(exception *)local_40);
  local_28[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_28,(ThrowInfo *)&DAT_1802a03a0);
}

