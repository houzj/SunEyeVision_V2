
undefined4 *
FUN_180641740(undefined4 *param_1,undefined8 *param_2,undefined8 param_3,longlong param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  longlong lVar7;
  ulonglong uVar8;
  
  *param_1 = 0;
  param_1[1] = *(undefined4 *)(param_4 + 0x10);
  *(undefined8 *)(param_1 + 2) = *(undefined8 *)(param_4 + 0x18);
  *(undefined8 *)(param_1 + 4) = *(undefined8 *)(param_4 + 0x20);
  *(undefined8 *)(param_1 + 10) = 0;
  *(undefined **)(param_1 + 6) = &UNK_1807e43e8;
  *(undefined4 **)(param_1 + 8) = param_1 + 0xe;
  *(undefined8 *)(param_1 + 0xc) = 0xb0;
  uVar4 = *(undefined4 *)(param_4 + 0x3c);
  uVar5 = *(undefined4 *)(param_4 + 0x40);
  uVar6 = *(undefined4 *)(param_4 + 0x44);
  param_1[0x3a] = *(undefined4 *)(param_4 + 0x38);
  param_1[0x3b] = uVar4;
  param_1[0x3c] = uVar5;
  param_1[0x3d] = uVar6;
  *(undefined8 *)(param_1 + 0x3e) = *(undefined8 *)(param_4 + 0x48);
  puVar1 = (undefined8 *)(param_1 + 0x40);
  *puVar1 = 0;
  *(undefined8 *)(param_1 + 0x42) = 0;
  if (puVar1 != param_2) {
    *(undefined8 *)(param_1 + 0x42) = param_2[1];
    param_2[1] = 0;
    uVar2 = *puVar1;
    *puVar1 = *param_2;
    *param_2 = uVar2;
  }
  lVar3 = *(longlong *)(param_4 + 0x50);
  lVar7 = *(longlong *)(param_4 + 0x58) + lVar3;
  uVar8 = (*(longlong *)(param_1 + 10) - lVar3) + lVar7;
  if (*(ulonglong *)(param_1 + 0xc) < uVar8) {
    (*(code *)**(undefined8 **)(param_1 + 6))(param_1 + 6,uVar8,param_2,param_4,0xfffffffffffffffe);
  }
  memmove(*(longlong *)(param_1 + 8) + *(longlong *)(param_1 + 10),lVar3,lVar7 - lVar3);
  *(ulonglong *)(param_1 + 10) = uVar8;
  return param_1;
}

