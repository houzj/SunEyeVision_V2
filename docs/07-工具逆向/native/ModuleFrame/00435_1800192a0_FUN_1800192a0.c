
/* WARNING: Removing unreachable block (ram,0x000180019310) */

void FUN_1800192a0(void)

{
  char *local_res10 [3];
  undefined **local_40 [3];
  undefined **local_28 [4];
  
  local_res10[0] = "invalid type specifier";
  std::exception::exception((exception *)local_40,local_res10);
  local_40[0] = fmt::v5::format_error::vftable;
  std::exception::exception((exception *)local_28,(exception *)local_40);
  local_28[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_28,(ThrowInfo *)&DAT_1802a03a0);
}

