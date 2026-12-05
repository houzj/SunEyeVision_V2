
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18072f530(uint *param_1,int param_2)

{
  int iVar1;
  int iVar2;
  undefined8 uVar3;
  uint uVar4;
  ulonglong uVar5;
  uint uVar6;
  ulonglong uVar7;
  longlong lVar8;
  ulonglong uVar9;
  int iVar10;
  undefined1 auStack_a8 [32];
  undefined1 auStack_88 [4];
  undefined4 uStack_84;
  undefined8 uStack_80;
  undefined1 auStack_78 [56];
  ulonglong uStack_40;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  uVar5 = 0;
  uStack_84 = 0;
  uVar4 = 0;
  if (*(char *)((longlong)param_1 + 9) == '\0') {
    if ((*(byte *)((longlong)param_1 + 10) & 0xf) == 0) {
      if (0x7f < (uint)(param_2 * 8)) {
        func_0x0001806f88b0();
      }
      switch((char)param_1[2]) {
      case '\x01':
      case '\x06':
      case '\x10':
        break;
      case '\x02':
      case '\a':
      case '\x0f':
        break;
      case '\x03':
      case '\x04':
        func_0x0001806f88f0(*(undefined8 *)param_1);
        break;
      case '\x05':
      case '\x0e':
        if ((-1 < (int)*param_1) && (0x7f < *param_1)) {
          func_0x0001806f88b0();
        }
        break;
      case '\b':
        break;
      case '\t':
        FUN_180571930(*(undefined8 *)param_1);
        break;
      case '\n':
        (**(code **)(**(longlong **)param_1 + 0x58))();
        break;
      case '\v':
        if ((*(byte *)((longlong)param_1 + 10) & 0xf0) == 0) {
          FUN_1806f19f0();
        }
        else {
          uVar4 = (**(code **)(**(longlong **)param_1 + 0x48))();
          if (0x7f < uVar4) {
            func_0x0001806f88b0(uVar4);
          }
        }
        break;
      case '\f':
        FUN_180709ab0(*(undefined8 *)param_1);
        break;
      case '\r':
        if (0x7f < *param_1) {
          func_0x0001806f88b0();
        }
        break;
      case '\x11':
        if (0x7f < ((int)*param_1 >> 0x1f ^ *param_1 * 2)) {
          func_0x0001806f88b0();
        }
        break;
      case '\x12':
        func_0x0001806f88f0(*(longlong *)param_1 >> 0x3f ^ *(longlong *)param_1 * 2);
      }
    }
  }
  else {
    iVar10 = 1;
    if (*(char *)((longlong)param_1 + 0xb) == '\0') {
      if (0x7f < (uint)(param_2 * 8)) {
        func_0x0001806f88b0();
      }
      switch((char)param_1[2]) {
      case '\x01':
      case '\x06':
      case '\x10':
        break;
      case '\x02':
      case '\a':
      case '\x0f':
        break;
      case '\x03':
        uVar7 = uVar5;
        if (0 < **(int **)param_1) {
          do {
            func_0x0001806f88f0(*(undefined8 *)(*(longlong *)(*(longlong *)param_1 + 8) + 8 + uVar7)
                               );
            uVar4 = (int)uVar5 + 1;
            uVar5 = (ulonglong)uVar4;
            uVar7 = uVar7 + 8;
          } while ((int)uVar4 < **(int **)param_1);
        }
        break;
      case '\x04':
        uVar7 = uVar5;
        if (0 < **(int **)param_1) {
          do {
            func_0x0001806f88f0(*(undefined8 *)(*(longlong *)(*(longlong *)param_1 + 8) + 8 + uVar7)
                               );
            uVar4 = (int)uVar5 + 1;
            uVar5 = (ulonglong)uVar4;
            uVar7 = uVar7 + 8;
          } while ((int)uVar4 < **(int **)param_1);
        }
        break;
      case '\x05':
        if (0 < **(int **)param_1) {
          lVar8 = 8;
          do {
            uVar4 = *(uint *)(lVar8 + *(longlong *)(*(longlong *)param_1 + 8));
            if ((-1 < (int)uVar4) && (0x7f < uVar4)) {
              func_0x0001806f88b0();
            }
            uVar4 = (int)uVar5 + 1;
            uVar5 = (ulonglong)uVar4;
            lVar8 = lVar8 + 4;
          } while ((int)uVar4 < **(int **)param_1);
        }
        break;
      case '\b':
        break;
      case '\t':
        uVar7 = uVar5;
        if (0 < *(int *)(*(longlong *)param_1 + 8)) {
          do {
            FUN_180571930(*(undefined8 *)(*(longlong *)(*(longlong *)param_1 + 0x10) + 8 + uVar7));
            uVar4 = (int)uVar5 + 1;
            uVar5 = (ulonglong)uVar4;
            uVar7 = uVar7 + 8;
          } while ((int)uVar4 < *(int *)(*(longlong *)param_1 + 8));
        }
        break;
      case '\n':
        uVar7 = uVar5;
        if (0 < *(int *)(*(longlong *)param_1 + 8)) {
          do {
            (**(code **)(**(longlong **)(*(longlong *)(*(longlong *)param_1 + 0x10) + 8 + uVar7) +
                        0x58))();
            uVar4 = (int)uVar5 + 1;
            uVar5 = (ulonglong)uVar4;
            uVar7 = uVar7 + 8;
          } while ((int)uVar4 < *(int *)(*(longlong *)param_1 + 8));
        }
        break;
      case '\v':
        uVar7 = uVar5;
        if (0 < *(int *)(*(longlong *)param_1 + 8)) {
          do {
            FUN_1806f19f0(*(undefined8 *)(*(longlong *)(*(longlong *)param_1 + 0x10) + 8 + uVar7));
            uVar4 = (int)uVar5 + 1;
            uVar5 = (ulonglong)uVar4;
            uVar7 = uVar7 + 8;
          } while ((int)uVar4 < *(int *)(*(longlong *)param_1 + 8));
        }
        break;
      case '\f':
        uVar7 = uVar5;
        if (0 < *(int *)(*(longlong *)param_1 + 8)) {
          do {
            FUN_180709ab0(*(undefined8 *)(*(longlong *)(*(longlong *)param_1 + 0x10) + 8 + uVar7));
            uVar4 = (int)uVar5 + 1;
            uVar5 = (ulonglong)uVar4;
            uVar7 = uVar7 + 8;
          } while ((int)uVar4 < *(int *)(*(longlong *)param_1 + 8));
        }
        break;
      case '\r':
        if (0 < **(int **)param_1) {
          lVar8 = 8;
          do {
            if (0x7f < *(uint *)(lVar8 + *(longlong *)(*(longlong *)param_1 + 8))) {
              func_0x0001806f88b0();
            }
            uVar4 = (int)uVar5 + 1;
            uVar5 = (ulonglong)uVar4;
            lVar8 = lVar8 + 4;
          } while ((int)uVar4 < **(int **)param_1);
        }
        break;
      case '\x0e':
        if (0 < **(int **)param_1) {
          lVar8 = 8;
          do {
            uVar4 = *(uint *)(lVar8 + *(longlong *)(*(longlong *)param_1 + 8));
            if ((-1 < (int)uVar4) && (0x7f < uVar4)) {
              func_0x0001806f88b0();
            }
            uVar4 = (int)uVar5 + 1;
            uVar5 = (ulonglong)uVar4;
            lVar8 = lVar8 + 4;
          } while ((int)uVar4 < **(int **)param_1);
        }
        break;
      case '\x11':
        if (0 < **(int **)param_1) {
          lVar8 = 8;
          do {
            iVar10 = *(int *)(lVar8 + *(longlong *)(*(longlong *)param_1 + 8));
            if (0x7f < (uint)(iVar10 >> 0x1f ^ iVar10 * 2)) {
              func_0x0001806f88b0();
            }
            uVar4 = (int)uVar5 + 1;
            uVar5 = (ulonglong)uVar4;
            lVar8 = lVar8 + 4;
          } while ((int)uVar4 < **(int **)param_1);
        }
        break;
      case '\x12':
        uVar7 = uVar5;
        if (0 < **(int **)param_1) {
          do {
            lVar8 = *(longlong *)(*(longlong *)(*(longlong *)param_1 + 8) + 8 + uVar7);
            func_0x0001806f88f0(lVar8 >> 0x3f ^ lVar8 * 2);
            uVar4 = (int)uVar5 + 1;
            uVar5 = (ulonglong)uVar4;
            uVar7 = uVar7 + 8;
          } while ((int)uVar4 < **(int **)param_1);
        }
      }
    }
    else {
      switch((char)param_1[2]) {
      case '\x01':
      case '\x06':
      case '\x10':
        uVar4 = **(int **)param_1 << 3;
        break;
      case '\x02':
      case '\a':
      case '\x0f':
        uVar4 = **(int **)param_1 << 2;
        break;
      case '\x03':
        uVar7 = uVar5;
        uVar9 = uVar5;
        if (0 < **(int **)param_1) {
          do {
            iVar10 = func_0x0001806f88f0(*(undefined8 *)
                                          (*(longlong *)(*(longlong *)param_1 + 8) + 8 + uVar9));
            uVar4 = (int)uVar5 + iVar10;
            uVar5 = (ulonglong)uVar4;
            uVar6 = (int)uVar7 + 1;
            uVar7 = (ulonglong)uVar6;
            uVar9 = uVar9 + 8;
          } while ((int)uVar6 < **(int **)param_1);
        }
        break;
      case '\x04':
        uVar7 = uVar5;
        uVar9 = uVar5;
        if (0 < **(int **)param_1) {
          do {
            iVar10 = func_0x0001806f88f0(*(undefined8 *)
                                          (*(longlong *)(*(longlong *)param_1 + 8) + 8 + uVar9));
            uVar4 = (int)uVar5 + iVar10;
            uVar5 = (ulonglong)uVar4;
            uVar6 = (int)uVar7 + 1;
            uVar7 = (ulonglong)uVar6;
            uVar9 = uVar9 + 8;
          } while ((int)uVar6 < **(int **)param_1);
        }
        break;
      case '\x05':
        if (0 < **(int **)param_1) {
          lVar8 = 8;
          uVar7 = uVar5;
          do {
            uVar4 = *(uint *)(lVar8 + *(longlong *)(*(longlong *)param_1 + 8));
            iVar2 = 10;
            if ((-1 < (int)uVar4) && (iVar2 = iVar10, 0x7f < uVar4)) {
              iVar2 = func_0x0001806f88b0();
            }
            uVar4 = (int)uVar5 + iVar2;
            uVar5 = (ulonglong)uVar4;
            uVar6 = (int)uVar7 + 1;
            uVar7 = (ulonglong)uVar6;
            lVar8 = lVar8 + 4;
          } while ((int)uVar6 < **(int **)param_1);
        }
        break;
      case '\b':
        uVar4 = **(uint **)param_1;
        break;
      case '\t':
      case '\n':
      case '\v':
      case '\f':
        auStack_88[0] = 0;
        uVar3 = func_0x0001806e5510(auStack_78,3,&UNK_180772010,0x62d);
        uVar3 = FUN_1806e5700(uVar3,&UNK_180771948);
        func_0x0001806e5630(auStack_88,uVar3);
        FUN_1806e55d0(auStack_78);
        break;
      case '\r':
        if (0 < **(int **)param_1) {
          lVar8 = 8;
          uVar7 = uVar5;
          do {
            iVar2 = iVar10;
            if (0x7f < *(uint *)(lVar8 + *(longlong *)(*(longlong *)param_1 + 8))) {
              iVar2 = func_0x0001806f88b0();
            }
            uVar4 = (int)uVar5 + iVar2;
            uVar5 = (ulonglong)uVar4;
            uVar6 = (int)uVar7 + 1;
            uVar7 = (ulonglong)uVar6;
            lVar8 = lVar8 + 4;
          } while ((int)uVar6 < **(int **)param_1);
        }
        break;
      case '\x0e':
        if (0 < **(int **)param_1) {
          lVar8 = 8;
          uVar7 = uVar5;
          do {
            uVar4 = *(uint *)(lVar8 + *(longlong *)(*(longlong *)param_1 + 8));
            iVar2 = 10;
            if ((-1 < (int)uVar4) && (iVar2 = iVar10, 0x7f < uVar4)) {
              iVar2 = func_0x0001806f88b0();
            }
            uVar4 = (int)uVar5 + iVar2;
            uVar5 = (ulonglong)uVar4;
            uVar6 = (int)uVar7 + 1;
            uVar7 = (ulonglong)uVar6;
            lVar8 = lVar8 + 4;
          } while ((int)uVar6 < **(int **)param_1);
        }
        break;
      case '\x11':
        if (0 < **(int **)param_1) {
          lVar8 = 8;
          uVar7 = uVar5;
          do {
            iVar2 = *(int *)(lVar8 + *(longlong *)(*(longlong *)param_1 + 8));
            iVar1 = iVar10;
            if (0x7f < (uint)(iVar2 >> 0x1f ^ iVar2 * 2)) {
              iVar1 = func_0x0001806f88b0();
            }
            uVar4 = (int)uVar5 + iVar1;
            uVar5 = (ulonglong)uVar4;
            uVar6 = (int)uVar7 + 1;
            uVar7 = (ulonglong)uVar6;
            lVar8 = lVar8 + 4;
          } while ((int)uVar6 < **(int **)param_1);
        }
        break;
      case '\x12':
        uVar7 = uVar5;
        uVar9 = uVar5;
        if (0 < **(int **)param_1) {
          do {
            lVar8 = *(longlong *)(*(longlong *)(*(longlong *)param_1 + 8) + 8 + uVar9);
            iVar10 = func_0x0001806f88f0(lVar8 >> 0x3f ^ lVar8 * 2);
            uVar4 = (int)uVar5 + iVar10;
            uVar5 = (ulonglong)uVar4;
            uVar6 = (int)uVar7 + 1;
            uVar7 = (ulonglong)uVar6;
            uVar9 = uVar9 + 8;
          } while ((int)uVar6 < **(int **)param_1);
        }
      }
      param_1[3] = uVar4;
      if (0 < (int)uVar4) {
        if (0x7f < uVar4) {
          func_0x0001806f88b0(uVar4);
        }
        if (0x7f < (param_2 * 8 | 2U)) {
          func_0x0001806f88b0();
        }
      }
    }
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_a8);
  return;
}

