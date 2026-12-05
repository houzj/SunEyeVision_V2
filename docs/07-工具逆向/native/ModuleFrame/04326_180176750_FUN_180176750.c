
void FUN_180176750(longlong param_1,longlong param_2)

{
  undefined4 uVar1;
  undefined4 uVar2;
  longlong *plVar3;
  longlong lVar4;
  undefined8 local_38;
  undefined8 uStack_30;
  undefined4 local_28;
  undefined4 uStack_24;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  longlong local_18;
  
  if (*(char *)(param_2 + 0x44) == '\0') {
    lVar4 = *(longlong *)(param_2 + 0x50);
  }
  else {
    lVar4 = *(longlong *)(param_2 + 0x60);
    if (lVar4 == 0) {
      lVar4 = *(longlong *)(param_2 + 0x30);
    }
  }
  plVar3 = *(longlong **)(param_2 + 0x10);
  if (0xf < (ulonglong)plVar3[3]) {
    plVar3 = (longlong *)*plVar3;
  }
  local_38._0_4_ = (undefined4)lVar4;
  uVar1 = (undefined4)local_38;
  local_38._4_4_ = (undefined4)((ulonglong)lVar4 >> 0x20);
  uVar2 = local_38._4_4_;
  uStack_30._0_4_ = SUB84(plVar3,0);
  uStack_30._4_4_ = (undefined4)((ulonglong)plVar3 >> 0x20);
  local_28 = (undefined4)local_38;
  uStack_24 = local_38._4_4_;
  uStack_20 = (undefined4)uStack_30;
  uStack_1c = uStack_30._4_4_;
  local_38 = lVar4;
  uStack_30 = (longlong)plVar3;
  local_18 = param_2;
  FUN_180171990(param_1 + 0x40,&local_38,&local_28,DAT_1802b1584);
  plVar3 = *(longlong **)(param_2 + 0x18);
  if (0xf < (ulonglong)plVar3[3]) {
    plVar3 = (longlong *)*plVar3;
  }
  uStack_30._0_4_ = SUB84(plVar3,0);
  uStack_30._4_4_ = (undefined4)((ulonglong)plVar3 >> 0x20);
  local_28 = uVar1;
  uStack_24 = uVar2;
  uStack_20 = (undefined4)uStack_30;
  uStack_1c = uStack_30._4_4_;
  local_38 = lVar4;
  uStack_30 = (longlong)plVar3;
  local_18 = param_2;
  FUN_180171990(param_1 + 0x80,&local_38,&local_28,DAT_1802b1584);
  return;
}

