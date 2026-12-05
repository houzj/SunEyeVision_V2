
void FUN_18014de18(longlong param_1,longlong param_2)

{
  longlong lVar1;
  longlong *plVar2;
  ushort uVar3;
  int iVar4;
  uint uVar5;
  undefined4 auStackX_8 [2];
  uint auStackX_10 [2];
  undefined4 *puVar6;
  longlong *plVar8;
  undefined4 auStack_28 [2];
  undefined8 uStack_20;
  undefined4 uVar7;
  undefined4 uVar9;
  
  lVar1 = param_2 + 0x68;
  plVar2 = (longlong *)(param_2 + 0x88);
  func_0x000180746610(plVar2,0,0x20);
  *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x80000;
  auStack_28[0] = 0;
  uStack_20 = 0x18085ddf8;
  func_0x000180746610(plVar2,0,0x20);
  if ((*(uint *)(param_2 + 0x38) & 0x100000) != 0) {
    *(ulonglong *)(param_2 + 0xa0) = *(ulonglong *)(param_2 + 0xb8) | 1;
  }
  auStackX_8[0] = 0;
  puVar6 = auStackX_8;
  plVar8 = plVar2;
  iVar4 = WSARecv(*(undefined8 *)(param_2 + 0xd8),auStack_28,1,auStackX_10,puVar6,plVar2,0);
  uVar7 = (undefined4)((ulonglong)puVar6 >> 0x20);
  uVar9 = (undefined4)((ulonglong)plVar8 >> 0x20);
  if (iVar4 == 0) {
    if ((*(uint *)(param_2 + 0x38) >> 0x12 & 1) != 0) {
      *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x20000;
      *(ulonglong *)(param_2 + 0x90) = (ulonglong)auStackX_10[0];
      *(int *)(param_2 + 0x60) = *(int *)(param_2 + 0x60) + 1;
      goto code_r0x00018014ded3;
    }
  }
  else {
    iVar4 = GetLastError();
    if (iVar4 != 0x3e5) {
      iVar4 = WSAGetLastError();
      if (iVar4 < 1) {
        uVar5 = WSAGetLastError();
      }
      else {
        uVar3 = WSAGetLastError();
        uVar5 = uVar3 | 0x80070000;
      }
      *(undefined8 *)(param_2 + 0xb0) = 0;
      *plVar2 = (longlong)(int)uVar5;
      if (*(longlong *)(param_1 + 0x50) == 0) {
        *(longlong *)(param_2 + 0xb0) = lVar1;
      }
      else {
        *(undefined8 *)(param_2 + 0xb0) = *(undefined8 *)(*(longlong *)(param_1 + 0x50) + 0x48);
        *(longlong *)(*(longlong *)(param_1 + 0x50) + 0x48) = lVar1;
      }
      *(longlong *)(param_1 + 0x50) = lVar1;
      *(int *)(param_2 + 0x60) = *(int *)(param_2 + 0x60) + 1;
      return;
    }
  }
  *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x20000;
  *(int *)(param_2 + 0x60) = *(int *)(param_2 + 0x60) + 1;
  if ((*(uint *)(param_2 + 0x38) & 0x100000) == 0) {
    return;
  }
  if (*(longlong *)(param_2 + 0xc0) != -1) {
    return;
  }
  iVar4 = RegisterWaitForSingleObject
                    ((longlong *)(param_2 + 0xc0),*(undefined8 *)(param_2 + 0xb8),FUN_18014db18,
                     lVar1,CONCAT44(uVar7,0xffffffff),CONCAT44(uVar9,4));
  if (iVar4 != 0) {
    return;
  }
  iVar4 = GetLastError();
  if (iVar4 < 1) {
    uVar5 = GetLastError();
  }
  else {
    uVar3 = GetLastError();
    uVar5 = uVar3 | 0x80070000;
  }
  *plVar2 = (longlong)(int)uVar5;
code_r0x00018014ded3:
  *(undefined8 *)(param_2 + 0xb0) = 0;
  if (*(longlong *)(param_1 + 0x50) == 0) {
    *(longlong *)(param_2 + 0xb0) = lVar1;
  }
  else {
    *(undefined8 *)(param_2 + 0xb0) = *(undefined8 *)(*(longlong *)(param_1 + 0x50) + 0x48);
    *(longlong *)(*(longlong *)(param_1 + 0x50) + 0x48) = lVar1;
  }
  *(longlong *)(param_1 + 0x50) = lVar1;
  return;
}

