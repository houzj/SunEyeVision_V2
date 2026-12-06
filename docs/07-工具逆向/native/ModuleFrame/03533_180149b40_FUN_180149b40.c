
/* WARNING: Removing unreachable block (ram,0x000180149bff) */

void FUN_180149b40(longlong param_1,undefined8 *param_2)

{
  undefined8 uVar1;
  undefined8 uVar2;
  char *local_res10;
  undefined8 local_88;
  undefined8 uStack_80;
  int local_78;
  undefined4 uStack_74;
  undefined **local_70 [3];
  undefined8 local_58;
  undefined8 uStack_50;
  undefined8 local_48;
  undefined4 local_40;
  undefined4 uStack_3c;
  undefined4 uStack_38;
  undefined4 uStack_34;
  undefined **local_30 [5];
  
  local_48 = 0xfffffffffffffffe;
  uVar1 = *param_2;
  uVar2 = param_2[1];
  local_40 = *(undefined4 *)(param_1 + 0x20);
  uStack_3c = *(undefined4 *)(param_1 + 0x24);
  uStack_38 = *(undefined4 *)(param_1 + 0x28);
  uStack_34 = *(undefined4 *)(param_1 + 0x2c);
  FUN_1800178e0(param_1 + 0x38,&local_40);
  local_58 = uVar1;
  uStack_50 = uVar2;
  FUN_18014ab60(param_1 + 0x38,&local_88,&local_58);
  if (local_78 != 0) {
    *(undefined8 *)(param_1 + 0x48) = local_88;
    *(undefined8 *)(param_1 + 0x50) = uStack_80;
    *(ulonglong *)(param_1 + 0x58) = CONCAT44(uStack_74,local_78);
    return;
  }
  local_res10 = "argument not found";
  std::exception::exception((exception *)local_70,&local_res10);
  local_70[0] = fmt::v5::format_error::vftable;
  std::exception::exception((exception *)local_30,(exception *)local_70);
  local_30[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_30,(ThrowInfo *)&DAT_1802a03a0);
}

