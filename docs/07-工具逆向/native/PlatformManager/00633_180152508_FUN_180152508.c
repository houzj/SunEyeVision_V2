
void FUN_180152508(longlong param_1,longlong param_2)

{
  longlong lVar1;
  longlong *plVar2;
  ushort uVar3;
  int iVar4;
  uint uVar5;
  undefined4 auStackX_8 [2];
  uint auStackX_10 [2];
  undefined4 auStack_28 [2];
  undefined8 uStack_20;
  
  lVar1 = param_2 + 0x50;
  plVar2 = (longlong *)(param_2 + 0x70);
  func_0x000180746610(plVar2,0,0x20);
  *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x80000;
  auStack_28[0] = 0;
  uStack_20 = 0x18085de28;
  auStackX_8[0] = 2;
  iVar4 = (**(code **)(param_2 + 0x148))
                    (*(undefined8 *)(param_2 + 0x40),auStack_28,1,auStackX_10,auStackX_8,plVar2,0);
  if (iVar4 == 0) {
    if ((*(uint *)(param_2 + 0x38) >> 0x12 & 1) != 0) {
      *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x20000;
      *(ulonglong *)(param_2 + 0x78) = (ulonglong)auStackX_10[0];
      *(int *)(param_2 + 0x48) = *(int *)(param_2 + 0x48) + 1;
      *(undefined8 *)(param_2 + 0x98) = 0;
      if (*(longlong *)(param_1 + 0x50) == 0) {
        *(longlong *)(param_2 + 0x98) = lVar1;
      }
      else {
        *(undefined8 *)(param_2 + 0x98) = *(undefined8 *)(*(longlong *)(param_1 + 0x50) + 0x48);
        *(longlong *)(*(longlong *)(param_1 + 0x50) + 0x48) = lVar1;
      }
      *(longlong *)(param_1 + 0x50) = lVar1;
      return;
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
      *(undefined8 *)(param_2 + 0x98) = 0;
      *plVar2 = (longlong)(int)uVar5;
      if (*(longlong *)(param_1 + 0x50) == 0) {
        *(longlong *)(param_2 + 0x98) = lVar1;
      }
      else {
        *(undefined8 *)(param_2 + 0x98) = *(undefined8 *)(*(longlong *)(param_1 + 0x50) + 0x48);
        *(longlong *)(*(longlong *)(param_1 + 0x50) + 0x48) = lVar1;
      }
      *(longlong *)(param_1 + 0x50) = lVar1;
      goto code_r0x00018015262c;
    }
  }
  *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x20000;
code_r0x00018015262c:
  *(int *)(param_2 + 0x48) = *(int *)(param_2 + 0x48) + 1;
  return;
}

