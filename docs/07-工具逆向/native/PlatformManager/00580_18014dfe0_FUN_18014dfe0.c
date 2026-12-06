
undefined8 FUN_18014dfe0(longlong param_1,undefined4 param_2,undefined8 param_3)

{
  int *piVar1;
  longlong *plVar2;
  undefined8 uVar3;
  int iVar4;
  undefined4 uVar5;
  undefined4 *puVar6;
  longlong lVar7;
  longlong lVar8;
  uint uVar9;
  ulonglong uVar10;
  undefined4 uStack_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  undefined1 auStack_28 [16];
  
  uVar9 = *(uint *)(param_1 + 0x38);
  uVar3 = *(undefined8 *)(param_1 + 0x10);
  if ((uVar9 & 0x800) != 0) {
    *(undefined8 *)(param_1 + 200) = param_3;
  }
  if ((uVar9 >> 8 & 1) == 0) {
    if ((uVar9 >> 10 & 1) == 0) {
      if ((uVar9 >> 9 & 1) == 0) {
        puVar6 = (undefined4 *)func_0x000180152df0(auStack_28);
        uStack_38 = *puVar6;
        uStack_34 = puVar6[1];
        uStack_30 = puVar6[2];
        uStack_2c = puVar6[3];
        iVar4 = FUN_18014868c(param_1,&uStack_38);
        if (iVar4 < 0) {
          return 0xffffffff;
        }
      }
      if ((*(longlong *)(param_1 + 0x100) == 0) &&
         (iVar4 = FUN_180152e7c(*(undefined8 *)(param_1 + 0xd8)), iVar4 == 0)) {
        uVar5 = 0x273f;
      }
      else {
        if (((*(uint *)(param_1 + 0x38) & 0x40000000) != 0) ||
           (iVar4 = listen(*(undefined8 *)(param_1 + 0xd8),param_2), iVar4 != -1)) {
          iVar4 = *(int *)(param_1 + 100);
          *(uint *)(param_1 + 0x38) = *(uint *)(param_1 + 0x38) | 0x800;
          uVar9 = *(uint *)(param_1 + 0x38);
          *(undefined8 *)(param_1 + 200) = param_3;
          *(int *)(param_1 + 100) = iVar4 + 1;
          if (((iVar4 == 0) && ((uVar9 & 0x40) == 0)) &&
             (*(uint *)(param_1 + 0x38) = uVar9 | 0x40, (uVar9 & 0x20) != 0)) {
            piVar1 = (int *)(*(longlong *)(param_1 + 0x10) + 0x10);
            *piVar1 = *piVar1 + 1;
          }
          uVar9 = (-(uint)((*(uint *)(param_1 + 0x38) & 0x8000000) != 0) & 0xffffffe1) + 0x20;
          if (*(longlong *)(param_1 + 0xe8) == 0) {
            lVar7 = func_0x000180746094(0x3200);
            *(longlong *)(param_1 + 0xe8) = lVar7;
            if (lVar7 == 0) {
              FUN_180149034(0xe,&UNK_1807c4840);
            }
            if (uVar9 != 0) {
              lVar7 = 0;
              uVar10 = (ulonglong)uVar9;
              do {
                plVar2 = (longlong *)(lVar7 + *(longlong *)(param_1 + 0xe8));
                plVar2[4] = 0;
                plVar2[10] = -1;
                plVar2[0x30] = -1;
                *(undefined4 *)(plVar2 + 1) = 9;
                *plVar2 = param_1;
                if ((*(uint *)(param_1 + 0x38) & 0x100000) == 0) {
                  plVar2[0x2f] = 0;
                }
                else {
                  lVar8 = CreateEventA(0,0,0,0);
                  plVar2[0x2f] = lVar8;
                  if (lVar8 == 0) {
                    uVar5 = GetLastError();
                    FUN_180149034(uVar5,&UNK_1807c48f0);
                  }
                }
                FUN_18014db54();
                lVar7 = lVar7 + 400;
                uVar10 = uVar10 - 1;
              } while (uVar10 != 0);
            }
            if (uVar9 < 0x20) {
              lVar7 = (longlong)(int)uVar9 * 400;
              uVar10 = (ulonglong)(0x20 - uVar9);
              do {
                lVar8 = *(longlong *)(param_1 + 0xe8);
                *(undefined8 *)(lVar7 + 0x20 + lVar8) = 0;
                *(undefined8 *)(lVar7 + 0x50 + lVar8) = 0xffffffffffffffff;
                *(undefined8 *)(lVar7 + 0x180 + lVar8) = 0xffffffffffffffff;
                *(undefined8 *)(lVar7 + 0x178 + lVar8) = 0;
                *(undefined4 *)(lVar7 + 8 + lVar8) = 9;
                *(longlong *)(lVar7 + lVar8) = param_1;
                lVar7 = lVar7 + 400;
                uVar10 = uVar10 - 1;
              } while (uVar10 != 0);
            }
          }
          return 0;
        }
        uVar5 = WSAGetLastError();
      }
    }
    else {
      uVar5 = *(undefined4 *)(param_1 + 0xe0);
    }
    FUN_180148494(uVar3,uVar5);
  }
  else {
    FUN_180148670(uVar3,0x13);
  }
  return 0xffffffff;
}

