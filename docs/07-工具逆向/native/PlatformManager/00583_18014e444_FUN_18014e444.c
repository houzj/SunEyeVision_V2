
undefined8
FUN_18014e444(longlong param_1,longlong param_2,longlong param_3,uint *param_4,int param_5,
             undefined8 param_6)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  ushort uVar4;
  undefined4 uVar5;
  int iVar6;
  uint uVar7;
  longlong lVar8;
  longlong lVar9;
  longlong *plVar10;
  
  plVar1 = (longlong *)(param_2 + 0x20);
  *(longlong *)(param_2 + 0x60) = param_3;
  *plVar1 = 0;
  *(undefined4 *)(param_2 + 8) = 3;
  *(undefined8 *)(param_2 + 0x50) = param_6;
  func_0x000180746610(plVar1,0,0x20);
  func_0x000180746610(plVar1,0,0x20);
  if ((*(uint *)(param_3 + 0x38) & 0x100000) != 0) {
    lVar8 = CreateEventA(0,0,0,0);
    *(longlong *)(param_2 + 0x80) = lVar8;
    if (lVar8 == 0) {
      uVar5 = GetLastError();
      FUN_180149034(uVar5,&UNK_1807c48f0);
    }
    *(undefined8 *)(param_2 + 0x88) = 0xffffffffffffffff;
    *(ulonglong *)(param_2 + 0x38) = *(ulonglong *)(param_2 + 0x80) | 1;
  }
  plVar10 = plVar1;
  iVar6 = WSASend(*(undefined8 *)(param_3 + 0xd8),param_4,param_5,&param_6,0,plVar1,0);
  uVar5 = (undefined4)((ulonglong)plVar10 >> 0x20);
  if (iVar6 == 0) {
    if ((*(uint *)(param_3 + 0x38) & 0x40000) != 0) {
      *(undefined8 *)(param_2 + 0x40) = 0;
      iVar6 = *(int *)(param_3 + 100);
      *(int *)(param_3 + 0x60) = *(int *)(param_3 + 0x60) + 1;
      *(int *)(param_3 + 200) = *(int *)(param_3 + 200) + 1;
      *(int *)(param_3 + 100) = iVar6 + 1;
      if (((iVar6 == 0) && (uVar7 = *(uint *)(param_3 + 0x38), (uVar7 & 0x40) == 0)) &&
         (*(uint *)(param_3 + 0x38) = uVar7 | 0x40, (uVar7 & 0x20) != 0)) {
        piVar2 = (int *)(*(longlong *)(param_3 + 0x10) + 0x10);
        *piVar2 = *piVar2 + 1;
      }
      plVar1 = (longlong *)(param_1 + 0x28);
      plVar10 = (longlong *)(param_2 + 0x10);
      lVar8 = *plVar1;
      *plVar10 = lVar8;
      *(longlong **)(lVar8 + 8) = plVar10;
      *(longlong **)(param_2 + 0x18) = plVar1;
      *plVar1 = (longlong)plVar10;
      goto code_r0x00018014e57d;
    }
  }
  else {
    iVar6 = GetLastError();
    if (iVar6 != 0x3e5) {
      uVar5 = WSAGetLastError();
      FUN_180148494(param_1,uVar5);
      return 0xffffffff;
    }
  }
  lVar8 = (longlong)param_5;
  lVar9 = 0;
  if (0 < lVar8) {
    do {
      uVar7 = *param_4;
      param_4 = param_4 + 4;
      lVar9 = lVar9 + (ulonglong)uVar7;
      lVar8 = lVar8 + -1;
    } while (lVar8 != 0);
  }
  *(longlong *)(param_2 + 0x40) = lVar9;
  iVar6 = *(int *)(param_3 + 100);
  *(int *)(param_3 + 0x60) = *(int *)(param_3 + 0x60) + 1;
  *(int *)(param_3 + 200) = *(int *)(param_3 + 200) + 1;
  *(int *)(param_3 + 100) = iVar6 + 1;
  if (((iVar6 == 0) && (uVar7 = *(uint *)(param_3 + 0x38), (uVar7 & 0x40) == 0)) &&
     (*(uint *)(param_3 + 0x38) = uVar7 | 0x40, (uVar7 & 0x20) != 0)) {
    piVar2 = (int *)(*(longlong *)(param_3 + 0x10) + 0x10);
    *piVar2 = *piVar2 + 1;
  }
  plVar10 = (longlong *)(param_1 + 0x28);
  plVar3 = (longlong *)(param_2 + 0x10);
  lVar8 = *plVar10;
  *plVar3 = lVar8;
  *(longlong **)(lVar8 + 8) = plVar3;
  *(longlong **)(param_2 + 0x18) = plVar10;
  *plVar10 = (longlong)plVar3;
  *(longlong *)(param_3 + 0x40) = *(longlong *)(param_3 + 0x40) + *(longlong *)(param_2 + 0x40);
  if ((*(uint *)(param_3 + 0x38) & 0x100000) == 0) {
    return 0;
  }
  iVar6 = RegisterWaitForSingleObject
                    (param_2 + 0x88,*(undefined8 *)(param_2 + 0x80),FUN_18014b06c,param_2,0xffffffff
                     ,CONCAT44(uVar5,0xc));
  if (iVar6 != 0) {
    return 0;
  }
  iVar6 = GetLastError();
  if (iVar6 < 1) {
    uVar7 = GetLastError();
  }
  else {
    uVar4 = GetLastError();
    uVar7 = uVar4 | 0x80070000;
  }
  *plVar1 = (longlong)(int)uVar7;
code_r0x00018014e57d:
  *(undefined8 *)(param_2 + 0x48) = 0;
  if (*(longlong *)(param_1 + 0x50) == 0) {
    *(longlong *)(param_2 + 0x48) = param_2;
  }
  else {
    *(undefined8 *)(param_2 + 0x48) = *(undefined8 *)(*(longlong *)(param_1 + 0x50) + 0x48);
    *(longlong *)(*(longlong *)(param_1 + 0x50) + 0x48) = param_2;
  }
  *(longlong *)(param_1 + 0x50) = param_2;
  return 0;
}

