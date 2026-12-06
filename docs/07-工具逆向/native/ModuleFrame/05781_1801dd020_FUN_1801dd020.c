
void FUN_1801dd020(longlong param_1,undefined4 param_2,undefined1 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong local_68;
  undefined8 uStack_60;
  undefined8 local_58;
  undefined4 local_50;
  undefined8 local_48;
  undefined4 local_40 [2];
  undefined4 local_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  undefined8 local_28;
  
  local_48 = 0xfffffffffffffffe;
  puVar3 = (undefined8 *)0x0;
  local_50 = 0;
  local_68 = 0;
  uStack_60 = 0;
  local_58 = 0;
  local_38 = 0;
  uStack_34 = 0;
  uStack_30 = 0;
  uStack_2c = 0;
  local_28 = 0;
  local_40[0] = param_2;
  lVar1 = FUN_1801dc3c0(0,local_40);
  FUN_1801dc6c0(param_1,&local_68,0,lVar1 + 0x20,lVar1);
  lVar1 = local_68;
  *(undefined8 *)(local_68 + 0x38) = param_4;
  if ((char)uStack_60 != '\0') {
    *(undefined1 *)(local_68 + 0x30) = param_3;
    *(undefined1 *)(local_68 + 0x31) = 1;
    *(undefined1 *)(local_68 + 0x33) = 0;
    if (*(longlong *)(param_1 + 0x10) == 0) {
      puVar2 = operator_new(0x18);
      if (puVar2 != (undefined8 *)0x0) {
        *puVar2 = 0;
        puVar2[1] = 0;
        puVar2[2] = 0;
        puVar3 = puVar2;
      }
    }
    else {
      puVar3 = (undefined8 *)FUN_1801dc320(*(longlong *)(param_1 + 0x10),0);
    }
    *(undefined8 **)(lVar1 + 0x28) = puVar3;
  }
  FUN_18000de60(*(undefined8 *)(lVar1 + 0x28));
  return;
}

