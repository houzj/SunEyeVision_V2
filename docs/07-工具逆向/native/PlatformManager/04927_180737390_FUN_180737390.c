
int FUN_180737390(longlong param_1,longlong param_2,uint param_3)

{
  uint uVar1;
  uint uVar2;
  longlong *plVar3;
  byte bVar4;
  undefined1 uVar5;
  int iVar6;
  undefined4 uVar7;
  longlong lVar8;
  int iVar9;
  ulonglong uVar10;
  longlong lVar11;
  int iVar12;
  ulonglong uVar13;
  
  iVar12 = 0;
  if (param_1 == 0) {
    return -0x66;
  }
  plVar3 = *(longlong **)(param_1 + 0x110);
  if (plVar3 == (longlong *)0x0) {
    return -0x66;
  }
  if (*plVar3 == 0) {
    return -100;
  }
  if (param_3 != 0) {
    plVar3[3] = param_2;
    *(uint *)(plVar3 + 4) = param_3;
    if (((ulonglong)plVar3[0x14] < (ulonglong)param_3) && ((int)plVar3[0x23] == 0)) {
      *(int *)(plVar3 + 4) = (int)plVar3[0x14];
    }
    if (((ulonglong)*(uint *)(plVar3 + 2) + plVar3[0x13] < (ulonglong)param_3) &&
       ((int)plVar3[0x23] != 0)) {
      *(uint *)(plVar3 + 4) = (int)plVar3[0x13] + *(uint *)(plVar3 + 2);
    }
    iVar6 = (int)plVar3[4];
    do {
      if (iVar6 == 0) {
        return iVar12;
      }
      if (((int)plVar3[2] == 0) && (uVar13 = plVar3[0x13], uVar13 != 0)) {
        uVar10 = 0x4000;
        if ((uVar13 < 0x4000) && (uVar10 = uVar13 & 0xffffffff, (int)uVar13 == 0)) {
          return 0;
        }
        iVar6 = func_0x00018073b8f0(plVar3 + 0x15,plVar3[0x20],plVar3[0x22] + plVar3[0xc],0);
        if (iVar6 != 0) {
          return -1;
        }
        iVar9 = (int)uVar10;
        iVar6 = (*(code *)plVar3[0x16])(plVar3[0x1c],plVar3[0x20],*plVar3);
        if (iVar6 != iVar9) {
          return -1;
        }
        if ((*(int *)(param_1 + 0x118) != 0) && (iVar9 != 0)) {
          lVar8 = 0;
          uVar13 = uVar10;
          do {
            lVar11 = *plVar3;
            bVar4 = func_0x000180735a50(param_1 + 0x120,*(undefined8 *)(param_1 + 0x130));
            bVar4 = bVar4 ^ *(byte *)(lVar11 + lVar8);
            *(byte *)(lVar11 + lVar8) = bVar4;
            uVar5 = FUN_1807376b0(param_1 + 0x120,*(undefined8 *)(param_1 + 0x130),(int)(char)bVar4)
            ;
            *(undefined1 *)(lVar8 + *plVar3) = uVar5;
            uVar13 = uVar13 - 1;
            lVar8 = lVar8 + 1;
          } while (uVar13 != 0);
        }
        *(int *)(plVar3 + 2) = iVar9;
        plVar3[0xc] = plVar3[0xc] + uVar10;
        plVar3[0x13] = plVar3[0x13] - uVar10;
        plVar3[1] = *plVar3;
      }
      if (((int)plVar3[0x21] == 0) || ((int)plVar3[0x23] != 0)) {
        uVar1 = *(uint *)(plVar3 + 2);
        if ((uVar1 == 0) && (plVar3[0x13] == 0)) {
          return iVar12;
        }
        if (*(uint *)(plVar3 + 4) < uVar1) {
          uVar1 = *(uint *)(plVar3 + 4);
        }
        if (uVar1 != 0) {
          uVar13 = (ulonglong)uVar1;
          lVar8 = 0;
          do {
            *(undefined1 *)(lVar8 + plVar3[3]) = *(undefined1 *)(lVar8 + plVar3[1]);
            uVar13 = uVar13 - 1;
            lVar8 = lVar8 + 1;
          } while (uVar13 != 0);
        }
        uVar13 = (ulonglong)uVar1;
        plVar3[0x11] = plVar3[0x11] + uVar13;
        uVar7 = func_0x0001807399c0((int)plVar3[0x12],plVar3[3],uVar1);
        plVar3[0x14] = plVar3[0x14] - uVar13;
        *(uint *)(plVar3 + 2) = (int)plVar3[2] - uVar1;
        *(uint *)(plVar3 + 4) = (int)plVar3[4] - uVar1;
        plVar3[3] = plVar3[3] + uVar13;
        plVar3[1] = plVar3[1] + uVar13;
        *(int *)((longlong)plVar3 + 0x24) = *(int *)((longlong)plVar3 + 0x24) + uVar1;
        *(undefined4 *)(plVar3 + 0x12) = uVar7;
        iVar12 = iVar12 + uVar1;
      }
      else if ((int)plVar3[0x21] != 0xc) {
        uVar1 = *(uint *)((longlong)plVar3 + 0x24);
        lVar8 = plVar3[3];
        iVar6 = FUN_180739d30(plVar3 + 1,2);
        if ((-1 < iVar6) && (plVar3[5] != 0)) {
          iVar6 = -3;
        }
        uVar2 = *(uint *)((longlong)plVar3 + 0x24);
        uVar13 = (ulonglong)uVar2 - (ulonglong)uVar1;
        plVar3[0x11] = plVar3[0x11] + uVar13;
        uVar7 = func_0x0001807399c0((int)plVar3[0x12],lVar8,uVar13 & 0xffffffff);
        plVar3[0x14] = plVar3[0x14] - uVar13;
        iVar12 = iVar12 + (uVar2 - uVar1);
        *(undefined4 *)(plVar3 + 0x12) = uVar7;
        if (iVar6 == 1) {
          return iVar12;
        }
        if (iVar6 != 0) {
          return iVar6;
        }
      }
      iVar6 = (int)plVar3[4];
    } while( true );
  }
  return 0;
}

