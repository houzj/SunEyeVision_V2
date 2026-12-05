
void FUN_1801dca70(longlong param_1,undefined4 param_2,undefined1 param_3,undefined1 param_4,
                  undefined8 param_5,undefined8 param_6)

{
  int *piVar1;
  longlong lVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  longlong local_58;
  undefined8 uStack_50;
  undefined8 local_48;
  undefined4 local_40;
  undefined4 local_38 [2];
  undefined4 local_30;
  undefined4 uStack_2c;
  undefined4 uStack_28;
  undefined4 uStack_24;
  undefined8 local_20;
  
  local_58 = 0;
  uStack_50 = 0;
  local_48 = 0;
  puVar4 = (undefined8 *)0x0;
  local_20 = 0;
  local_30 = 0;
  uStack_2c = 0;
  uStack_28 = 0;
  uStack_24 = 0;
  local_40 = 0;
  local_38[0] = param_2;
  lVar2 = FUN_1801dc3c0(0,local_38);
  FUN_1801dc6c0(param_1,&local_58,0,lVar2 + 0x20,lVar2);
  lVar2 = local_58;
  *(undefined8 *)(local_58 + 0x38) = param_6;
  if ((char)uStack_50 != '\0') {
    *(undefined1 *)(local_58 + 0x30) = param_3;
    *(undefined1 *)(local_58 + 0x31) = 1;
    *(undefined1 *)(local_58 + 0x33) = param_4;
    if (*(longlong *)(param_1 + 0x10) == 0) {
      puVar3 = operator_new(0x10);
      if (puVar3 != (undefined8 *)0x0) {
        *puVar3 = 0;
        puVar3[1] = 0;
        puVar4 = puVar3;
      }
    }
    else {
      puVar4 = (undefined8 *)FUN_1801dc0a0(*(longlong *)(param_1 + 0x10),0);
    }
    *(undefined8 **)(lVar2 + 0x28) = puVar4;
  }
  piVar1 = *(int **)(lVar2 + 0x28);
  if (*piVar1 == piVar1[1]) {
    FUN_18000efb0(piVar1,piVar1[1] + 1);
  }
  *(undefined8 *)(*(longlong *)(piVar1 + 2) + 8 + (longlong)*piVar1 * 8) = param_5;
  *piVar1 = *piVar1 + 1;
  return;
}

