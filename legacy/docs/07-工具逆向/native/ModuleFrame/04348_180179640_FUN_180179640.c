
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_180179640(longlong *param_1,longlong param_2)

{
  byte *pbVar1;
  char cVar2;
  undefined8 *puVar3;
  longlong lVar4;
  longlong *plVar5;
  char cVar6;
  uint uVar7;
  longlong *plVar8;
  char *pcVar9;
  longlong *plVar10;
  undefined8 *_Buf1;
  ulonglong uVar11;
  longlong *plVar12;
  int iVar13;
  undefined8 *_Buf2;
  ulonglong uVar14;
  longlong *plVar15;
  undefined8 *puVar16;
  char *pcVar17;
  int iVar18;
  longlong lVar19;
  ulonglong _Size;
  ulonglong uVar20;
  longlong lVar21;
  undefined1 auStack_78 [32];
  longlong *local_58;
  longlong *local_50;
  ldiv_t local_48;
  ulonglong local_40;
  
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  local_50 = (longlong *)((ulonglong)local_50 & 0xffffffff00000000);
  plVar15 = param_1 + 7;
  local_58 = param_1;
  if (plVar15 != (longlong *)*(longlong *)(param_2 + 0x18)) {
    FUN_180006470(plVar15,*(longlong *)(param_2 + 0x18),0,0xffffffffffffffff);
  }
  lVar19 = param_1[1];
  if (0xf < (ulonglong)param_1[10]) {
    plVar15 = (longlong *)*plVar15;
  }
  local_50 = plVar15;
  FUN_180191ed0((ldiv_t *)(lVar19 + 0x178),&local_48,&local_50);
  if (((local_48 == *(ldiv_t *)(lVar19 + 0x178)) ||
      (lVar19 = *(longlong *)((longlong)local_48 + 0x18), lVar19 == 0)) ||
     (cVar6 = FUN_180182c70(lVar19,param_2), cVar6 == '\0')) {
    plVar15 = (longlong *)param_1[1];
    iVar18 = 0;
    if (plVar15[1] - *plVar15 >> 5 != 0) {
      puVar3 = *(undefined8 **)(param_2 + 0x18);
      puVar16 = (undefined8 *)*plVar15;
      uVar11 = puVar3[2];
      uVar20 = puVar3[3];
      do {
        _Buf2 = puVar3;
        if (0xf < uVar20) {
          _Buf2 = (undefined8 *)*puVar3;
        }
        uVar14 = puVar16[2];
        _Buf1 = puVar16;
        if (0xf < (ulonglong)puVar16[3]) {
          _Buf1 = (undefined8 *)*puVar16;
        }
        _Size = uVar11;
        if (uVar14 < uVar11) {
          _Size = uVar14;
        }
        if (_Size == 0) {
          uVar7 = 0;
        }
        else {
          uVar7 = memcmp(_Buf1,_Buf2,_Size);
        }
        if (uVar7 == 0) {
          if (uVar11 <= uVar14) {
            uVar7 = (uint)(uVar14 != uVar11);
            goto LAB_18017976e;
          }
        }
        else {
LAB_18017976e:
          if (uVar7 == 0) {
            FUN_1801772e0(local_58,param_2,iVar18);
            return 0;
          }
        }
        iVar18 = iVar18 + 1;
        puVar16 = puVar16 + 4;
        param_1 = local_58;
      } while ((ulonglong)(longlong)iVar18 < (ulonglong)(plVar15[1] - *plVar15 >> 5));
    }
    if (*(longlong *)(*param_1 + 8) != 0) {
      FUN_18008d420();
      iVar18 = 0;
      if (0 < *(int *)(param_2 + 0x30)) {
        lVar19 = 0;
LAB_1801797d0:
        lVar21 = param_1[1];
        pcVar17 = *(char **)(lVar19 + 8 + *(longlong *)(param_2 + 0x38));
        if (0xf < *(ulonglong *)(pcVar17 + 0x18)) {
          pcVar17 = *(char **)pcVar17;
        }
        uVar20 = 0xcbf29ce484222325;
        uVar11 = 0xffffffffffffffff;
        do {
          uVar11 = uVar11 + 1;
        } while (pcVar17[uVar11] != '\0');
        uVar14 = 0;
        if (uVar11 != 0) {
          do {
            pbVar1 = (byte *)(pcVar17 + uVar14);
            uVar14 = uVar14 + 1;
            uVar20 = (uVar20 ^ *pbVar1) * 0x100000001b3;
          } while (uVar14 < uVar11);
        }
        local_48 = ldiv(((uint)(uVar20 >> 0x20) ^ (uint)uVar20) & 0x7fffffff,0x1f31d);
        iVar13 = local_48.rem * 0x41a7 + local_48.quot * -0xb14;
        if (iVar13 < 0) {
          iVar13 = iVar13 + 0x7fffffff;
        }
        uVar11 = (longlong)iVar13 & *(ulonglong *)(lVar21 + 0x1a0);
        if (*(ulonglong *)(lVar21 + 0x1a8) <= uVar11) {
          uVar11 = uVar11 + (-1 - (*(ulonglong *)(lVar21 + 0x1a0) >> 1));
        }
        lVar4 = *(longlong *)(lVar21 + 0x188);
        plVar15 = *(longlong **)(lVar21 + 0x178);
        plVar12 = *(longlong **)(lVar4 + uVar11 * 0x10);
        do {
          plVar8 = plVar15;
          if (*(longlong **)(lVar4 + uVar11 * 0x10) != plVar15) {
            plVar8 = (longlong *)**(undefined8 **)(lVar4 + uVar11 * 0x10 + 8);
          }
          plVar10 = plVar15;
          plVar5 = local_50;
          if (plVar12 == plVar8) goto LAB_180179938;
          pcVar9 = (char *)plVar12[2];
          lVar21 = (longlong)pcVar17 - (longlong)pcVar9;
          do {
            cVar6 = *pcVar9;
            cVar2 = pcVar9[lVar21];
            if (cVar6 != cVar2) break;
            pcVar9 = pcVar9 + 1;
          } while (cVar2 != '\0');
          if (cVar6 == cVar2) goto LAB_1801798ef;
          plVar12 = (longlong *)*plVar12;
        } while( true );
      }
LAB_180179984:
      lVar19 = param_1[1];
      lVar21 = *(longlong *)(lVar19 + 8);
      if (0xf < *(ulonglong *)(lVar21 + -8)) {
        operator_delete(*(void **)(lVar21 + -0x20));
      }
      *(undefined8 *)(lVar21 + -8) = 0xf;
      *(undefined8 *)(lVar21 + -0x10) = 0;
      *(undefined1 *)(lVar21 + -0x20) = 0;
      plVar15 = (longlong *)(lVar19 + 8);
      *plVar15 = *plVar15 + -0x20;
    }
    lVar19 = FUN_180179af0(param_1,param_2);
  }
  return lVar19;
LAB_1801798ef:
  lVar21 = plVar12[2] - (longlong)pcVar17;
  do {
    cVar6 = *pcVar17;
    cVar2 = pcVar17[lVar21];
    if (cVar6 != cVar2) break;
    pcVar17 = pcVar17 + 1;
  } while (cVar2 != '\0');
  plVar10 = plVar12;
  plVar5 = plVar12;
  if (cVar6 != cVar2) {
    plVar10 = plVar15;
    local_58 = plVar15;
    plVar5 = local_50;
  }
LAB_180179938:
  local_50 = plVar5;
  if (((plVar10 == plVar15) || (plVar10[3] == 0)) &&
     ((*(longlong *)(*param_1 + 0x18) == 0 || (lVar21 = FUN_180183970(), lVar21 == 0)))) {
    FUN_18018a390();
  }
  iVar18 = iVar18 + 1;
  lVar19 = lVar19 + 8;
  if (*(int *)(param_2 + 0x30) <= iVar18) goto LAB_180179984;
  goto LAB_1801797d0;
}

