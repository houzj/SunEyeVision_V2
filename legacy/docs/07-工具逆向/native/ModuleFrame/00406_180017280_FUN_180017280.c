
/* WARNING: Removing unreachable block (ram,0x000180017337) */

longlong * FUN_180017280(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  char *local_res10;
  undefined **local_50 [3];
  undefined **local_38 [3];
  longlong local_20;
  longlong lStack_18;
  longlong local_10;
  
  FUN_180017200(param_1 + 0x20);
  if ((int)param_2[2] == 1) {
    lVar1 = *param_2;
    local_20 = *(longlong *)(lVar1 + 0x10);
    lStack_18 = *(longlong *)(lVar1 + 0x18);
    local_10 = *(longlong *)(lVar1 + 0x20);
    *param_2 = local_20;
    param_2[1] = lStack_18;
    param_2[2] = local_10;
  }
  if ((int)param_2[2] != 0) {
    return param_2;
  }
  local_res10 = "argument index out of range";
  std::exception::exception((exception *)local_50,&local_res10);
  local_50[0] = fmt::v5::format_error::vftable;
  std::exception::exception((exception *)local_38,(exception *)local_50);
  local_38[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_38,(ThrowInfo *)&DAT_1802a03a0);
}

