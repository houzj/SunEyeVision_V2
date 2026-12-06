
/* WARNING: Removing unreachable block (ram,0x00018014ffd3) */

short * FUN_18014feb0(longlong *param_1,short *param_2,short *param_3)

{
  short *psVar1;
  longlong *plVar2;
  longlong lVar3;
  char *local_res20;
  undefined4 local_b8;
  undefined2 local_b4;
  undefined4 local_b0;
  undefined4 local_ac;
  undefined2 local_a8;
  undefined4 *local_a0;
  longlong *local_98;
  undefined4 local_90;
  undefined **local_88 [3];
  longlong local_70;
  longlong local_68;
  undefined4 *local_60;
  longlong *local_58;
  undefined1 local_50 [8];
  undefined **local_48 [3];
  undefined8 local_30;
  
  local_30 = 0xfffffffffffffffe;
  lVar3 = (longlong)param_2 - *param_1 >> 1;
  *param_1 = *param_1 + lVar3 * 2;
  param_1[1] = param_1[1] - lVar3;
  switch((int)param_1[0xb]) {
  default:
    local_b8 = 0;
    local_b4 = 0x20;
    local_b0 = 0;
    local_ac = 0xffffffff;
    local_a8 = 0;
    local_90 = (undefined4)param_1[0xb];
    local_a0 = &local_b8;
    local_98 = param_1;
    if (((param_2 == param_3) ||
        (psVar1 = (short *)FUN_18014afe0(param_2,param_3,&local_a0), psVar1 == param_3)) ||
       (*psVar1 != 0x7d)) {
      local_res20 = "missing \'}\' in format string";
      std::exception::exception((exception *)local_88,&local_res20);
      local_88[0] = fmt::v5::format_error::vftable;
      std::exception::exception((exception *)local_48,(exception *)local_88);
      local_48[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_48,(ThrowInfo *)&DAT_1802a03a0);
    }
    lVar3 = (longlong)psVar1 - *param_1 >> 1;
    *param_1 = *param_1 + lVar3 * 2;
    param_1[1] = param_1[1] - lVar3;
    local_70 = param_1[3];
    local_68 = param_1[6];
    local_60 = &local_b8;
    local_58 = param_1;
    plVar2 = (longlong *)FUN_18014fc30(local_50,&local_70,param_1 + 9);
    param_1[3] = *plVar2;
    break;
  case 0xd:
    (*(code *)param_1[10])(param_1[9],param_1);
    psVar1 = (short *)*param_1;
  }
  return psVar1;
}

