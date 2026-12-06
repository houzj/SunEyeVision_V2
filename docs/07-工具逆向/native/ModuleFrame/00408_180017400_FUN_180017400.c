
/* WARNING: Removing unreachable block (ram,0x00018001747a) */

longlong FUN_180017400(undefined8 param_1,longlong param_2)

{
  char *local_res10;
  undefined **local_40 [3];
  undefined **local_28 [4];
  
  if (-1 < param_2) {
    return param_2;
  }
  local_res10 = "negative precision";
  std::exception::exception((exception *)local_40,&local_res10);
  local_40[0] = fmt::v5::format_error::vftable;
  std::exception::exception((exception *)local_28,(exception *)local_40);
  local_28[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_28,(ThrowInfo *)&DAT_1802a03a0);
}

