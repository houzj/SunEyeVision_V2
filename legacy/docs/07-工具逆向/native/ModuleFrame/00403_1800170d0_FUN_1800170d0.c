
/* WARNING: Removing unreachable block (ram,0x00018001714b) */

int FUN_1800170d0(longlong param_1)

{
  int iVar1;
  char *local_res10 [3];
  undefined **local_40 [3];
  undefined **local_28 [4];
  
  iVar1 = *(int *)(param_1 + 0x10);
  if (-1 < iVar1) {
    *(int *)(param_1 + 0x10) = iVar1 + 1;
    return iVar1;
  }
  local_res10[0] = "cannot switch from manual to automatic argument indexing";
  std::exception::exception((exception *)local_40,local_res10);
  local_40[0] = fmt::v5::format_error::vftable;
  std::exception::exception((exception *)local_28,(exception *)local_40);
  local_28[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_28,(ThrowInfo *)&DAT_1802a03a0);
}

