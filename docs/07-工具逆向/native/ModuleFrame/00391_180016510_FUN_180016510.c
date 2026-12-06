
/* WARNING: Removing unreachable block (ram,0x00018001659e) */

void FUN_180016510(longlong param_1)

{
  uint uVar1;
  char *local_res10 [3];
  undefined **local_40 [3];
  undefined **local_28 [4];
  
  FUN_1800165b0();
  uVar1 = *(uint *)(param_1 + 0x10);
  if ((uVar1 - 1 < 7) && ((7 < uVar1 || ((0x94U >> (uVar1 & 0x1f) & 1) == 0)))) {
    local_res10[0] = "format specifier requires signed argument";
    std::exception::exception((exception *)local_40,local_res10);
    local_40[0] = fmt::v5::format_error::vftable;
    std::exception::exception((exception *)local_28,(exception *)local_40);
    local_28[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_28,(ThrowInfo *)&DAT_1802a03a0);
  }
  return;
}

