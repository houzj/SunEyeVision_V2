
ulonglong FUN_1801e4bd0(ulonglong *param_1)

{
  int *piVar1;
  int iVar2;
  undefined1 auVar3 [16];
  int *piVar4;
  longlong lVar5;
  longlong lVar6;
  longlong lVar7;
  DWORD DVar8;
  int iVar9;
  ulonglong uVar10;
  undefined1 (*pauVar11) [16];
  ulonglong uVar12;
  ulonglong uVar13;
  bool bVar14;
  undefined8 uStack_50;
  int iStack_40;
  undefined1 local_38 [32];
  
  uVar12 = 0;
  if (*param_1 == 0) {
    return 0x16;
  }
  uVar13 = uVar12;
  if (0xfffffffffffffffc < *param_1) {
    uVar10 = FUN_1801e72a0();
    uVar13 = uVar10 & 0xffffffff;
    if ((int)uVar10 != 0) {
      return uVar10;
    }
  }
  piVar4 = (int *)*param_1;
  iVar9 = piVar4[2];
  if (-1 < iVar9) {
    if (iVar9 == 0) {
      LOCK();
      iVar9 = *piVar4;
      *piVar4 = 1;
      UNLOCK();
      if (iVar9 == 0) {
        return uVar13;
      }
      LOCK();
      iVar9 = *piVar4;
      *piVar4 = -1;
      UNLOCK();
      while( true ) {
        if (iVar9 == 0) {
          return uVar13;
        }
        DVar8 = WaitForSingleObject(*(HANDLE *)(piVar4 + 8),0xffffffff);
        if (DVar8 != 0) break;
        LOCK();
        iVar9 = *piVar4;
        *piVar4 = -1;
        UNLOCK();
      }
    }
    else {
      pauVar11 = (undefined1 (*) [16])FUN_1801e5980(local_38);
      auVar3 = *pauVar11;
      LOCK();
      iVar2 = *piVar4;
      if (iVar2 == 0) {
        *piVar4 = 1;
      }
      UNLOCK();
      if (iVar2 == 0) {
        piVar4[1] = 1;
        *(undefined1 (*) [16])(piVar4 + 4) = auVar3;
        return uVar13;
      }
      if ((*(longlong *)(piVar4 + 4) == auVar3._0_8_) &&
         (uStack_50._0_4_ = (int)*(undefined8 *)(piVar4 + 6), (int)uStack_50 == auVar3._8_4_)) {
        if (iVar9 != 1) {
          return 0x24;
        }
        piVar4[1] = piVar4[1] + 1;
        return uVar13;
      }
      LOCK();
      iVar9 = *piVar4;
      *piVar4 = -1;
      UNLOCK();
      while( true ) {
        if (iVar9 == 0) {
          if ((int)uVar13 == 0) {
            piVar4[1] = 1;
            piVar4[4] = auVar3._0_4_;
            piVar4[5] = auVar3._4_4_;
            piVar4[6] = auVar3._8_4_;
            piVar4[7] = auVar3._12_4_;
            return uVar13;
          }
          return uVar13;
        }
        DVar8 = WaitForSingleObject(*(HANDLE *)(piVar4 + 8),0xffffffff);
        if (DVar8 != 0) break;
        LOCK();
        iVar9 = *piVar4;
        *piVar4 = -1;
        UNLOCK();
      }
    }
    return 0x16;
  }
  lVar5 = *(longlong *)(piVar4 + 10);
  LOCK();
  piVar1 = (int *)(lVar5 + 8);
  iVar2 = *piVar1;
  *piVar1 = *piVar1;
  UNLOCK();
  if (iVar2 == 2) {
LAB_1801e4f15:
    uVar13 = 0x7f;
  }
  else {
    pauVar11 = (undefined1 (*) [16])FUN_1801e5980();
    auVar3 = *pauVar11;
    lVar7 = auVar3._0_8_;
    if (iVar9 == -1) {
      LOCK();
      iVar9 = *piVar4;
      *piVar4 = 1;
      UNLOCK();
      if (iVar9 != 0) {
        do {
          piVar1 = (int *)(*(longlong *)(*param_1 + 0x28) + 8);
          LOCK();
          iVar9 = *piVar1;
          bVar14 = iVar9 == -1;
          if (bVar14) {
            *piVar1 = 1;
            iVar9 = -1;
          }
          UNLOCK();
          if (bVar14) {
            uVar13 = 0x85;
          }
          else {
            uVar13 = uVar12;
            if (iVar9 == 2) {
              uVar13 = 0x7f;
              goto LAB_1801e4dfd;
            }
          }
          if ((int)uVar13 != 0) goto LAB_1801e4dfd;
          LOCK();
          iVar9 = *piVar4;
          *piVar4 = -1;
          UNLOCK();
          if (iVar9 == 0) break;
          DVar8 = WaitForSingleObject(*(HANDLE *)(piVar4 + 8),0xffffffff);
          if (DVar8 != 0) {
            return 0x16;
          }
          LOCK();
          piVar1 = (int *)(lVar5 + 8);
          iVar9 = *piVar1;
          *piVar1 = *piVar1;
          UNLOCK();
          if (iVar9 == 2) {
            SetEvent(*(HANDLE *)(piVar4 + 8));
            return 0x7f;
          }
        } while( true );
      }
      if ((int)uVar13 != 0) {
LAB_1801e4dfd:
        if ((int)uVar13 != 0x85) {
          return uVar13;
        }
      }
      uVar12 = *param_1;
      *(int *)(uVar12 + 0x10) = auVar3._0_4_;
      *(int *)(uVar12 + 0x14) = auVar3._4_4_;
      *(int *)(uVar12 + 0x18) = auVar3._8_4_;
      *(int *)(uVar12 + 0x1c) = auVar3._12_4_;
    }
    else {
      LOCK();
      iVar2 = *piVar4;
      if (iVar2 == 0) {
        *piVar4 = 1;
      }
      UNLOCK();
      if (iVar2 != 0) {
        if ((*(longlong *)(piVar4 + 4) == lVar7) &&
           (iStack_40 = (int)*(undefined8 *)(piVar4 + 6), iStack_40 == auVar3._8_4_)) {
          if (iVar9 != -2) {
            return 0x24;
          }
          piVar4[1] = piVar4[1] + 1;
          return uVar13;
        }
        do {
          piVar1 = (int *)(*(longlong *)(*param_1 + 0x28) + 8);
          LOCK();
          iVar9 = *piVar1;
          bVar14 = iVar9 == -1;
          if (bVar14) {
            *piVar1 = 1;
            iVar9 = -1;
          }
          UNLOCK();
          if (bVar14) {
            uVar13 = 0x85;
          }
          else {
            uVar13 = uVar12;
            if (iVar9 == 2) goto LAB_1801e4f15;
          }
          if ((int)uVar13 != 0) {
            if ((int)uVar13 != 0x85) {
              return uVar13;
            }
LAB_1801e4f2b:
            uStack_50 = auVar3._8_8_;
            piVar4[1] = 1;
            uVar12 = *param_1;
            lVar5 = *(longlong *)(uVar12 + 0x28);
            *(longlong *)(uVar12 + 0x10) = lVar7;
            *(undefined8 *)(uVar12 + 0x18) = uStack_50;
            lVar6 = *(longlong *)(lVar7 + 0x178);
            *(undefined8 *)(lVar5 + 0x10) = 0;
            if (lVar6 == 0) {
              *(undefined8 *)(lVar5 + 0x18) = 0;
            }
            else {
              *(undefined8 *)(lVar5 + 0x18) = *(undefined8 *)(lVar7 + 0x178);
              *(longlong *)(*(longlong *)(lVar7 + 0x178) + 0x10) = lVar5;
            }
            *(longlong *)(lVar7 + 0x178) = lVar5;
            return uVar13;
          }
          LOCK();
          iVar9 = *piVar4;
          *piVar4 = -1;
          UNLOCK();
          if (iVar9 == 0) goto LAB_1801e4f2b;
          DVar8 = WaitForSingleObject(*(HANDLE *)(piVar4 + 8),0xffffffff);
          if (DVar8 != 0) {
            return 0x16;
          }
          LOCK();
          piVar1 = (int *)(lVar5 + 8);
          iVar9 = *piVar1;
          *piVar1 = *piVar1;
          UNLOCK();
        } while (iVar9 != 2);
        SetEvent(*(HANDLE *)(piVar4 + 8));
        goto LAB_1801e4f15;
      }
      piVar4[1] = 1;
      uVar12 = *param_1;
      *(undefined1 (*) [16])(uVar12 + 0x10) = auVar3;
    }
    lVar5 = *(longlong *)(uVar12 + 0x28);
    lVar6 = *(longlong *)(lVar7 + 0x178);
    *(undefined8 *)(lVar5 + 0x10) = 0;
    if (lVar6 == 0) {
      *(undefined8 *)(lVar5 + 0x18) = 0;
      *(longlong *)(lVar7 + 0x178) = lVar5;
    }
    else {
      *(undefined8 *)(lVar5 + 0x18) = *(undefined8 *)(lVar7 + 0x178);
      *(longlong *)(*(longlong *)(lVar7 + 0x178) + 0x10) = lVar5;
      *(longlong *)(lVar7 + 0x178) = lVar5;
    }
  }
  return uVar13;
}

