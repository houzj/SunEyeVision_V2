
/* WARNING: Removing unreachable block (ram,0x0001800171d5) */

undefined8 FUN_180017160(longlong param_1,undefined4 param_2)

{
  char *local_res8;
  undefined4 local_res10;
  undefined **local_40 [3];
  undefined **local_28 [4];
  
  if (0 < *(int *)(param_1 + 0x10)) {
    local_res8 = "cannot switch from automatic to manual argument indexing";
    local_res10 = param_2;
    std::exception::exception((exception *)local_40,&local_res8);
    local_40[0] = fmt::v5::format_error::vftable;
    local_res10 = CONCAT31(local_res10._1_3_,1);
    std::exception::exception((exception *)local_28,(exception *)local_40);
    local_28[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_28,(ThrowInfo *)&DAT_1802a03a0);
  }
  *(undefined4 *)(param_1 + 0x10) = 0xffffffff;
  return 1;
}

