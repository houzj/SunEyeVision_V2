
/* WARNING: Removing unreachable block (ram,0x0001800178ba) */

void FUN_180017820(undefined4 *param_1)

{
  ulonglong uVar1;
  char *local_res20;
  undefined **local_38 [3];
  undefined **local_20 [3];
  
  uVar1 = FUN_180017650();
  if (uVar1 < 0x80000000) {
    *param_1 = (int)uVar1;
    return;
  }
  local_res20 = "number is too big";
  std::exception::exception((exception *)local_38,&local_res20);
  local_38[0] = fmt::v5::format_error::vftable;
  std::exception::exception((exception *)local_20,(exception *)local_38);
  local_20[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_20,(ThrowInfo *)&DAT_1802a03a0);
}

