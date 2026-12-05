
ulonglong FUN_180742200(ulonglong *param_1)

{
  int *piVar1;
  int iVar2;
  undefined1 auVar3 [16];
  int *piVar4;
  longlong lVar5;
  longlong lVar6;
  longlong lVar7;
  int iVar8;
  ulonglong uVar9;
  undefined1 (*pauVar10) [16];
  ulonglong uVar11;
  ulonglong uVar12;
  bool bVar13;
  undefined8 uStack_50;
  int iStack_40;
  undefined1 auStack_38 [32];
  
  uVar11 = 0;
  if (*param_1 == 0) {
    return 0x16;
  }
  uVar12 = uVar11;
  if (0xfffffffffffffffc < *param_1) {
    uVar9 = FUN_1807446b0();
    uVar12 = uVar9 & 0xffffffff;
    if ((int)uVar9 != 0) {
      return uVar9;
    }
  }
  piVar4 = (int *)*param_1;
  iVar8 = piVar4[2];
  if (-1 < iVar8) {
    if (iVar8 == 0) {
      LOCK();
      iVar8 = *piVar4;
      *piVar4 = 1;
      UNLOCK();
      if (iVar8 == 0) {
        return uVar12;
      }
      LOCK();
      iVar8 = *piVar4;
      *piVar4 = -1;
      UNLOCK();
      while( true ) {
        if (iVar8 == 0) {
          return uVar12;
        }
        iVar8 = WaitForSingleObject(*(undefined8 *)(piVar4 + 8),0xffffffff);
        if (iVar8 != 0) break;
        LOCK();
        iVar8 = *piVar4;
        *piVar4 = -1;
        UNLOCK();
      }
    }
    else {
      pauVar10 = (undefined1 (*) [16])FUN_180742fb0(auStack_38);
      auVar3 = *pauVar10;
      LOCK();
      iVar2 = *piVar4;
      if (iVar2 == 0) {
        *piVar4 = 1;
      }
      UNLOCK();
      if (iVar2 == 0) {
        piVar4[1] = 1;
        *(undefined1 (*) [16])(piVar4 + 4) = auVar3;
        return uVar12;
      }
      if ((*(longlong *)(piVar4 + 4) == auVar3._0_8_) &&
         (uStack_50._0_4_ = (int)*(undefined8 *)(piVar4 + 6), (int)uStack_50 == auVar3._8_4_)) {
        if (iVar8 != 1) {
          return 0x24;
        }
        piVar4[1] = piVar4[1] + 1;
        return uVar12;
      }
      LOCK();
      iVar8 = *piVar4;
      *piVar4 = -1;
      UNLOCK();
      while( true ) {
        if (iVar8 == 0) {
          if ((int)uVar12 == 0) {
            piVar4[1] = 1;
            piVar4[4] = auVar3._0_4_;
            piVar4[5] = auVar3._4_4_;
            piVar4[6] = auVar3._8_4_;
            piVar4[7] = auVar3._12_4_;
            return uVar12;
          }
          return uVar12;
        }
        iVar8 = WaitForSingleObject(*(undefined8 *)(piVar4 + 8),0xffffffff);
        if (iVar8 != 0) break;
        LOCK();
        iVar8 = *piVar4;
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
code_r0x000180742545:
    uVar12 = 0x7f;
  }
  else {
    pauVar10 = (undefined1 (*) [16])FUN_180742fb0();
    auVar3 = *pauVar10;
    lVar7 = auVar3._0_8_;
    if (iVar8 == -1) {
      LOCK();
      iVar8 = *piVar4;
      *piVar4 = 1;
      UNLOCK();
      if (iVar8 != 0) {
        do {
          piVar1 = (int *)(*(longlong *)(*param_1 + 0x28) + 8);
          LOCK();
          iVar8 = *piVar1;
          bVar13 = iVar8 == -1;
          if (bVar13) {
            *piVar1 = 1;
            iVar8 = -1;
          }
          UNLOCK();
          if (bVar13) {
            uVar12 = 0x85;
          }
          else {
            uVar12 = uVar11;
            if (iVar8 == 2) {
              uVar12 = 0x7f;
              goto code_r0x00018074242d;
            }
          }
          if ((int)uVar12 != 0) goto code_r0x00018074242d;
          LOCK();
          iVar8 = *piVar4;
          *piVar4 = -1;
          UNLOCK();
          if (iVar8 == 0) break;
          iVar8 = WaitForSingleObject(*(undefined8 *)(piVar4 + 8),0xffffffff);
          if (iVar8 != 0) {
            return 0x16;
          }
          LOCK();
          piVar1 = (int *)(lVar5 + 8);
          iVar8 = *piVar1;
          *piVar1 = *piVar1;
          UNLOCK();
          if (iVar8 == 2) {
            SetEvent(*(undefined8 *)(piVar4 + 8));
            return 0x7f;
          }
        } while( true );
      }
      if ((int)uVar12 != 0) {
code_r0x00018074242d:
        if ((int)uVar12 != 0x85) {
          return uVar12;
        }
      }
      uVar11 = *param_1;
      *(int *)(uVar11 + 0x10) = auVar3._0_4_;
      *(int *)(uVar11 + 0x14) = auVar3._4_4_;
      *(int *)(uVar11 + 0x18) = auVar3._8_4_;
      *(int *)(uVar11 + 0x1c) = auVar3._12_4_;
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
          if (iVar8 != -2) {
            return 0x24;
          }
          piVar4[1] = piVar4[1] + 1;
          return uVar12;
        }
        do {
          piVar1 = (int *)(*(longlong *)(*param_1 + 0x28) + 8);
          LOCK();
          iVar8 = *piVar1;
          bVar13 = iVar8 == -1;
          if (bVar13) {
            *piVar1 = 1;
            iVar8 = -1;
          }
          UNLOCK();
          if (bVar13) {
            uVar12 = 0x85;
          }
          else {
            uVar12 = uVar11;
            if (iVar8 == 2) goto code_r0x000180742545;
          }
          if ((int)uVar12 != 0) {
            if ((int)uVar12 != 0x85) {
              return uVar12;
            }
code_r0x00018074255b:
            uStack_50 = auVar3._8_8_;
            piVar4[1] = 1;
            uVar11 = *param_1;
            lVar5 = *(longlong *)(uVar11 + 0x28);
            *(longlong *)(uVar11 + 0x10) = lVar7;
            *(undefined8 *)(uVar11 + 0x18) = uStack_50;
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
            return uVar12;
          }
          LOCK();
          iVar8 = *piVar4;
          *piVar4 = -1;
          UNLOCK();
          if (iVar8 == 0) goto code_r0x00018074255b;
          iVar8 = WaitForSingleObject(*(undefined8 *)(piVar4 + 8),0xffffffff);
          if (iVar8 != 0) {
            return 0x16;
          }
          LOCK();
          piVar1 = (int *)(lVar5 + 8);
          iVar8 = *piVar1;
          *piVar1 = *piVar1;
          UNLOCK();
        } while (iVar8 != 2);
        SetEvent(*(undefined8 *)(piVar4 + 8));
        goto code_r0x000180742545;
      }
      piVar4[1] = 1;
      uVar11 = *param_1;
      *(undefined1 (*) [16])(uVar11 + 0x10) = auVar3;
    }
    lVar5 = *(longlong *)(uVar11 + 0x28);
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
  return uVar12;
}

