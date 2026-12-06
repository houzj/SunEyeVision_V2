
/* WARNING: Removing unreachable block (ram,0x0001800173d9) */

longlong FUN_180017360(undefined8 param_1,int param_2)

{
  char *local_res8;
  undefined1 local_res10;
  undefined **local_40 [3];
  undefined **local_28 [4];
  
  if (-1 < param_2) {
    return (longlong)param_2;
  }
  local_res8 = "negative precision";
  std::exception::exception((exception *)local_40,&local_res8);
  local_40[0] = fmt::v5::format_error::vftable;
  local_res10 = 1;
  std::exception::exception((exception *)local_28,(exception *)local_40);
  local_28[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_28,(ThrowInfo *)&DAT_1802a03a0);
}

