
byte FUN_1801615b0(longlong *param_1,uint param_2)

{
  longlong lVar1;
  uint uVar2;
  uint uVar3;
  byte bVar4;
  uint uVar5;
  uint uVar6;
  uint uVar7;
  int iVar8;
  int iVar9;
  
  iVar9 = *(int *)(*param_1 + 8);
  uVar7 = (int)param_1[3] - 5;
  if (*(uint *)((longlong)param_1 + 0x44) < uVar7) {
    uVar7 = *(uint *)((longlong)param_1 + 0x44);
  }
  iVar8 = 0;
  while( true ) {
    uVar3 = *(uint *)(*param_1 + 0x18);
    uVar2 = *(int *)((longlong)param_1 + 0x1714) + 0x2a >> 3;
    if (uVar3 < uVar2) break;
    uVar3 = uVar3 - uVar2;
    uVar6 = *(int *)((longlong)param_1 + 0x94) - *(int *)((longlong)param_1 + 0x84);
    uVar5 = *(int *)(*param_1 + 8) + uVar6;
    uVar2 = 0xffff;
    if (uVar5 < 0xffff) {
      uVar2 = uVar5;
    }
    if (uVar3 < uVar2) {
      uVar2 = uVar3;
    }
    if ((uVar2 < uVar7) &&
       ((((uVar2 == 0 && (param_2 != 4)) || (param_2 == 0)) || (uVar2 != uVar5)))) break;
    if ((param_2 == 4) && (uVar2 == uVar5)) {
      iVar8 = 1;
    }
    else {
      iVar8 = 0;
    }
    FUN_1801660d0(param_1,0,0,iVar8);
    *(byte *)((ulonglong)((int)param_1[5] - 4) + param_1[2]) = (byte)uVar2;
    bVar4 = (byte)(uVar2 >> 8);
    *(byte *)((ulonglong)((int)param_1[5] - 3) + param_1[2]) = bVar4;
    *(byte *)((ulonglong)((int)param_1[5] - 2) + param_1[2]) = ~(byte)uVar2;
    *(byte *)((ulonglong)((int)param_1[5] - 1) + param_1[2]) = ~bVar4;
    FUN_1801637c0(*param_1);
    if (uVar6 != 0) {
      if (uVar2 < uVar6) {
        uVar6 = uVar2;
      }
      memcpy(*(void **)(*param_1 + 0x10),
             (void *)((longlong)*(int *)((longlong)param_1 + 0x84) + param_1[10]),(ulonglong)uVar6);
      *(longlong *)(*param_1 + 0x10) = *(longlong *)(*param_1 + 0x10) + (ulonglong)uVar6;
      *(int *)(*param_1 + 0x18) = *(int *)(*param_1 + 0x18) - uVar6;
      *(int *)(*param_1 + 0x1c) = *(int *)(*param_1 + 0x1c) + uVar6;
      *(int *)((longlong)param_1 + 0x84) = *(int *)((longlong)param_1 + 0x84) + uVar6;
      uVar2 = uVar2 - uVar6;
    }
    if (uVar2 != 0) {
      FUN_180163ad0(*param_1,*(undefined8 *)(*param_1 + 0x10));
      *(longlong *)(*param_1 + 0x10) = *(longlong *)(*param_1 + 0x10) + (ulonglong)uVar2;
      *(int *)(*param_1 + 0x18) = *(int *)(*param_1 + 0x18) - uVar2;
      *(int *)(*param_1 + 0x1c) = *(int *)(*param_1 + 0x1c) + uVar2;
    }
    if (iVar8 != 0) break;
  }
  uVar7 = iVar9 - (int)((longlong *)*param_1)[1];
  if (uVar7 != 0) {
    uVar3 = *(uint *)((longlong)param_1 + 0x44);
    if (uVar7 < uVar3) {
      if ((uint)((int)param_1[0xb] - *(int *)((longlong)param_1 + 0x94)) <= uVar7) {
        uVar2 = *(int *)((longlong)param_1 + 0x94) - uVar3;
        *(uint *)((longlong)param_1 + 0x94) = uVar2;
        memcpy((void *)param_1[10],(void *)((ulonglong)uVar3 + param_1[10]),(ulonglong)uVar2);
        if (*(uint *)(param_1 + 0x2e1) < 2) {
          *(uint *)(param_1 + 0x2e1) = *(uint *)(param_1 + 0x2e1) + 1;
        }
      }
      memcpy((void *)((ulonglong)*(uint *)((longlong)param_1 + 0x94) + param_1[10]),
             (void *)(*(longlong *)*param_1 - (ulonglong)uVar7),(ulonglong)uVar7);
      *(int *)((longlong)param_1 + 0x94) = *(int *)((longlong)param_1 + 0x94) + uVar7;
    }
    else {
      *(undefined4 *)(param_1 + 0x2e1) = 2;
      memcpy((void *)param_1[10],(void *)(*(longlong *)*param_1 - (ulonglong)uVar3),(ulonglong)uVar3
            );
      *(undefined4 *)((longlong)param_1 + 0x94) = *(undefined4 *)((longlong)param_1 + 0x44);
    }
    *(undefined4 *)((longlong)param_1 + 0x84) = *(undefined4 *)((longlong)param_1 + 0x94);
    uVar3 = *(int *)((longlong)param_1 + 0x44) - *(int *)((longlong)param_1 + 0x170c);
    if (uVar3 < uVar7) {
      uVar7 = uVar3;
    }
    *(uint *)((longlong)param_1 + 0x170c) = *(int *)((longlong)param_1 + 0x170c) + uVar7;
  }
  uVar7 = *(uint *)((longlong)param_1 + 0x94);
  if (*(uint *)(param_1 + 0x2e3) < uVar7) {
    *(uint *)(param_1 + 0x2e3) = uVar7;
  }
  if (iVar8 != 0) {
    return 3;
  }
  if ((((param_2 & 0xfffffffb) != 0) && (*(int *)(*param_1 + 8) == 0)) &&
     (uVar7 == *(uint *)((longlong)param_1 + 0x84))) {
    return 1;
  }
  uVar3 = ((int)param_1[0xb] - uVar7) - 1;
  if (uVar3 < *(uint *)(*param_1 + 8)) {
    uVar2 = *(uint *)((longlong)param_1 + 0x44);
    if ((int)uVar2 <= *(int *)((longlong)param_1 + 0x84)) {
      *(uint *)((longlong)param_1 + 0x84) = *(int *)((longlong)param_1 + 0x84) - uVar2;
      *(uint *)((longlong)param_1 + 0x94) = uVar7 - uVar2;
      memcpy((void *)param_1[10],(void *)(param_1[10] + (ulonglong)uVar2),(ulonglong)(uVar7 - uVar2)
            );
      if (*(uint *)(param_1 + 0x2e1) < 2) {
        *(uint *)(param_1 + 0x2e1) = *(uint *)(param_1 + 0x2e1) + 1;
      }
      uVar3 = uVar3 + *(int *)((longlong)param_1 + 0x44);
    }
  }
  lVar1 = *param_1;
  if (*(uint *)(lVar1 + 8) < uVar3) {
    uVar3 = *(uint *)(lVar1 + 8);
  }
  if (uVar3 != 0) {
    FUN_180163ad0(lVar1,(ulonglong)*(uint *)((longlong)param_1 + 0x94) + param_1[10],uVar3);
    *(int *)((longlong)param_1 + 0x94) = *(int *)((longlong)param_1 + 0x94) + uVar3;
  }
  uVar7 = *(uint *)((longlong)param_1 + 0x94);
  if (*(uint *)(param_1 + 0x2e3) < uVar7) {
    *(uint *)(param_1 + 0x2e3) = uVar7;
  }
  uVar3 = (int)param_1[3] - (*(int *)((longlong)param_1 + 0x1714) + 0x2a >> 3);
  if (0xffff < uVar3) {
    uVar3 = 0xffff;
  }
  uVar2 = uVar3;
  if (*(uint *)((longlong)param_1 + 0x44) < uVar3) {
    uVar2 = *(uint *)((longlong)param_1 + 0x44);
  }
  uVar7 = uVar7 - *(int *)((longlong)param_1 + 0x84);
  if ((uVar2 <= uVar7) ||
     ((((iVar9 = 0, uVar7 != 0 || (param_2 == 4)) && (param_2 != 0)) &&
      ((*(int *)(*param_1 + 8) == 0 && (uVar7 <= uVar3)))))) {
    uVar2 = uVar7;
    if (uVar3 < uVar7) {
      uVar2 = uVar3;
    }
    if (((param_2 == 4) && (*(int *)(*param_1 + 8) == 0)) && (uVar2 == uVar7)) {
      iVar9 = 1;
    }
    else {
      iVar9 = 0;
    }
    FUN_1801660d0(param_1,(longlong)*(int *)((longlong)param_1 + 0x84) + param_1[10],uVar2,iVar9);
    *(int *)((longlong)param_1 + 0x84) = *(int *)((longlong)param_1 + 0x84) + uVar2;
    FUN_1801637c0(*param_1);
  }
  return -(iVar9 != 0) & 2;
}

