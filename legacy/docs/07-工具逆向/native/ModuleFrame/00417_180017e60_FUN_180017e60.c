
/* WARNING: Removing unreachable block (ram,0x000180017edc) */

void FUN_180017e60(longlong param_1)

{
  char *local_res10 [3];
  undefined **local_40 [3];
  undefined **local_28 [4];
  
  if ((6 < *(int *)(param_1 + 0x10) - 1U) && (*(int *)(param_1 + 0x10) != 0xc)) {
    return;
  }
  local_res10[0] = "precision not allowed for this argument type";
  std::exception::exception((exception *)local_40,local_res10);
  local_40[0] = fmt::v5::format_error::vftable;
  std::exception::exception((exception *)local_28,(exception *)local_40);
  local_28[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_28,(ThrowInfo *)&DAT_1802a03a0);
}

