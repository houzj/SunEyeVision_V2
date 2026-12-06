
void FUN_18014fe78(longlong param_1,longlong param_2)

{
  longlong lVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  ushort uVar5;
  int iVar6;
  uint uVar7;
  undefined4 *puVar8;
  undefined8 uVar9;
  undefined1 auStack_18 [16];
  
  lVar1 = param_2 + 0x68;
  func_0x000180746610(param_2 + 0x88,0,0x20);
  puVar8 = (undefined4 *)(**(code **)(param_2 + 0x48))(auStack_18,param_2,0x2000);
  uVar2 = puVar8[1];
  uVar3 = puVar8[2];
  uVar4 = puVar8[3];
  *(undefined4 *)(param_2 + 0xe8) = *puVar8;
  *(undefined4 *)(param_2 + 0xec) = uVar2;
  *(undefined4 *)(param_2 + 0xf0) = uVar3;
  *(undefined4 *)(param_2 + 0xf4) = uVar4;
  if (*(longlong *)(param_2 + 0xe0) == 0) {
    uVar9 = GetCurrentProcess();
    iVar6 = DuplicateHandle(uVar9,*(undefined8 *)(param_2 + 0xd8),uVar9,param_2 + 0xe0,0,0,2);
    if (iVar6 != 0) goto code_r0x00018014ff58;
    *(undefined8 *)(param_2 + 0xe0) = 0;
  }
  else {
code_r0x00018014ff58:
    iVar6 = QueueUserWorkItem(FUN_18014fdbc,lVar1,0x10);
    if (iVar6 != 0) goto code_r0x00018014ff7c;
  }
  iVar6 = GetLastError();
  if (iVar6 < 1) {
    uVar7 = GetLastError();
  }
  else {
    uVar5 = GetLastError();
    uVar7 = uVar5 | 0x80070000;
  }
  *(undefined8 *)(param_2 + 0xb0) = 0;
  *(longlong *)(param_2 + 0x88) = (longlong)(int)uVar7;
  if (*(longlong *)(param_1 + 0x50) == 0) {
    *(longlong *)(param_2 + 0xb0) = lVar1;
  }
  else {
    *(undefined8 *)(param_2 + 0xb0) = *(undefined8 *)(*(longlong *)(param_1 + 0x50) + 0x48);
    *(longlong *)(*(longlong *)(param_1 + 0x50) + 0x48) = lVar1;
  }
  *(longlong *)(param_1 + 0x50) = lVar1;
code_r0x00018014ff7c:
  *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x20000;
  *(int *)(param_2 + 0x60) = *(int *)(param_2 + 0x60) + 1;
  return;
}

