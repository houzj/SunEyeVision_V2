
/* WARNING: Removing unreachable block (ram,0x00018014ad10) */

void FUN_18014ac60(longlong *param_1,undefined8 *param_2)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined1 local_res10 [8];
  char *local_res18 [2];
  undefined **local_c8 [3];
  undefined4 local_b0;
  undefined4 uStack_ac;
  undefined4 uStack_a8;
  undefined4 uStack_a4;
  int local_a0;
  undefined8 local_98;
  undefined8 local_88;
  undefined8 uStack_80;
  undefined **local_78 [3];
  undefined4 local_60;
  undefined4 uStack_5c;
  undefined4 uStack_58;
  undefined4 uStack_54;
  undefined4 local_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  
  local_98 = 0xfffffffffffffffe;
  uVar2 = *param_2;
  uVar3 = param_2[1];
  lVar1 = param_1[1];
  local_60 = *(undefined4 *)(lVar1 + 0x20);
  uStack_5c = *(undefined4 *)(lVar1 + 0x24);
  uStack_58 = *(undefined4 *)(lVar1 + 0x28);
  uStack_54 = *(undefined4 *)(lVar1 + 0x2c);
  FUN_1800178e0(lVar1 + 0x38,&local_60);
  local_88 = uVar2;
  uStack_80 = uVar3;
  FUN_18014ab60(lVar1 + 0x38,&local_b0,&local_88);
  if (local_a0 != 0) {
    local_48 = local_b0;
    uStack_44 = uStack_ac;
    uStack_40 = uStack_a8;
    uStack_3c = uStack_a4;
    FUN_18014aaa0(*param_1 + 0xc,&local_48,local_res10);
    return;
  }
  local_res18[0] = "argument not found";
  std::exception::exception((exception *)local_c8,local_res18);
  local_c8[0] = fmt::v5::format_error::vftable;
  std::exception::exception((exception *)local_78,(exception *)local_c8);
  local_78[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_78,(ThrowInfo *)&DAT_1802a03a0);
}

