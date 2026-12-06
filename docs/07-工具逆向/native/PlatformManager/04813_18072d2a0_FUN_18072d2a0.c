
undefined8 FUN_18072d2a0(longlong param_1,longlong param_2,longlong *param_3)

{
  byte *pbVar1;
  longlong lVar2;
  char cVar3;
  longlong *plVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  undefined4 uStack_28;
  undefined4 uStack_24;
  
  uStack_28 = 0;
  cVar3 = FUN_180731940(param_1,*(undefined4 *)(param_2 + 0x38),param_2,&uStack_28);
  if (cVar3 == '\0') {
    pbVar1 = (byte *)(CONCAT44(uStack_24,uStack_28) + 10);
    *pbVar1 = *pbVar1 & 0xf0;
    puVar6 = (undefined8 *)CONCAT44(uStack_24,uStack_28);
    if ((*(byte *)((longlong)puVar6 + 10) & 0xf0) != 0) {
      lVar2 = *(longlong *)*puVar6;
      uVar5 = (**(code **)(*param_3 + 8))(param_3,*(undefined8 *)(param_2 + 0x68));
      uVar5 = (**(code **)(lVar2 + 0x18))(*(undefined8 *)CONCAT44(uStack_24,uStack_28),uVar5);
      return uVar5;
    }
  }
  else {
    *(undefined1 *)(CONCAT44(uStack_24,uStack_28) + 8) = *(undefined1 *)(param_2 + 0x3c);
    *(undefined1 *)(CONCAT44(uStack_24,uStack_28) + 9) = 0;
    *(undefined1 *)(CONCAT44(uStack_24,uStack_28) + 0xb) = 0;
    plVar4 = (longlong *)(**(code **)(*param_3 + 8))(param_3,*(undefined8 *)(param_2 + 0x68));
    pbVar1 = (byte *)(CONCAT44(uStack_24,uStack_28) + 10);
    *pbVar1 = *pbVar1 & 0xf;
    uVar5 = (**(code **)(*plVar4 + 0x10))(plVar4,*(undefined8 *)(param_1 + 0x10));
    *(undefined8 *)CONCAT44(uStack_24,uStack_28) = uVar5;
    pbVar1 = (byte *)(CONCAT44(uStack_24,uStack_28) + 10);
    *pbVar1 = *pbVar1 & 0xf0;
    puVar6 = (undefined8 *)CONCAT44(uStack_24,uStack_28);
  }
  return *puVar6;
}

