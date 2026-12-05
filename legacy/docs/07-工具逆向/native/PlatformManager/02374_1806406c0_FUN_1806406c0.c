
void FUN_1806406c0(undefined8 *param_1,char *param_2)

{
  ulonglong *puVar1;
  ulonglong uVar2;
  char cVar3;
  longlong *plVar4;
  undefined8 **ppuVar5;
  undefined8 *puVar6;
  undefined8 uVar7;
  code *pcVar8;
  longlong lVar9;
  int iVar10;
  undefined8 **ppuVar11;
  char *pcVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  longlong *plVar15;
  undefined8 *puVar16;
  undefined4 uVar17;
  char *pcVar18;
  undefined8 *puStackX_8;
  undefined8 *puStackX_10;
  undefined8 *puStackX_18;
  undefined8 *puStackX_20;
  longlong lStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined4 uStack_60;
  undefined4 uStack_5c;
  undefined4 uStack_58;
  undefined4 uStack_54;
  undefined4 uStack_50;
  undefined4 uStack_4c;
  
  uStack_70 = 0xfffffffffffffffe;
  pcVar18 = param_2;
  if (0xf < *(ulonglong *)(param_2 + 0x18)) {
    pcVar18 = *(char **)param_2;
  }
  pcVar18 = pcVar18 + *(longlong *)(param_2 + 0x10);
  puVar14 = (undefined8 *)0x0;
  puStackX_18 = (undefined8 *)0x0;
  puVar1 = param_1 + 0xf;
  plVar4 = (longlong *)param_1[0x10];
  puStackX_8 = param_1;
  for (plVar15 = (longlong *)*puVar1; plVar15 != plVar4; plVar15 = plVar15 + 1) {
    puVar13 = (undefined8 *)*plVar15;
    if (puVar13 != (undefined8 *)0x0) {
      (**(code **)*puVar13)(puVar13,1);
    }
  }
  param_1[0x10] = *puVar1;
  if (0xf < *(ulonglong *)(param_2 + 0x18)) {
    param_2 = *(char **)param_2;
  }
  puVar13 = param_1;
  if (param_2 != pcVar18) {
    do {
      if (*param_2 == '%') {
        if (puVar14 != (undefined8 *)0x0) {
          puStackX_18 = (undefined8 *)0x0;
          ppuVar11 = (undefined8 **)param_1[0x10];
          puVar16 = puVar14;
          puStackX_10 = puVar14;
          if ((&puStackX_10 < ppuVar11) &&
             (ppuVar5 = (undefined8 **)*puVar1, ppuVar5 <= &puStackX_10)) {
            if (ppuVar11 == (undefined8 **)param_1[0x11]) {
              FUN_180646220(puVar1);
            }
            puVar14 = (undefined8 *)
                      (*puVar1 + ((longlong)&puStackX_10 - (longlong)ppuVar5 >> 3) * 8);
            puVar6 = (undefined8 *)param_1[0x10];
            if (puVar6 != (undefined8 *)0x0) {
              uVar7 = *puVar14;
              *puVar14 = 0;
              *puVar6 = uVar7;
              puVar16 = puStackX_10;
            }
          }
          else {
            if (ppuVar11 == (undefined8 **)param_1[0x11]) {
              FUN_180646220(puVar1);
            }
            if ((undefined8 *)param_1[0x10] != (undefined8 *)0x0) {
              puVar16 = (undefined8 *)0x0;
              *(undefined8 *)param_1[0x10] = puVar14;
            }
          }
          param_1[0x10] = param_1[0x10] + 8;
          puVar14 = (undefined8 *)0x0;
          if (puVar16 != (undefined8 *)0x0) {
            (**(code **)*puVar16)(puVar16,1);
          }
        }
        pcVar12 = param_2 + 1;
        puStackX_20 = (undefined8 *)0x80;
        if (pcVar12 == pcVar18) {
          uStack_60 = 0;
          uVar17 = uStack_60;
code_r0x0001806408a1:
          uStack_60 = uVar17;
          uStack_68 = (undefined8 *)0x0;
        }
        else {
          if (*pcVar12 == '-') {
            uVar17 = 1;
code_r0x000180640829:
            pcVar12 = param_2 + 2;
          }
          else {
            if (*pcVar12 == '=') {
              uVar17 = 2;
              goto code_r0x000180640829;
            }
            uVar17 = 0;
          }
          if ((pcVar12 == pcVar18) || (iVar10 = isdigit(*pcVar12), iVar10 == 0))
          goto code_r0x0001806408a1;
          puVar16 = (undefined8 *)(longlong)(*pcVar12 + -0x30);
          puStackX_10 = puVar16;
          pcVar12 = pcVar12 + 1;
          if (pcVar12 != pcVar18) {
            do {
              iVar10 = isdigit(*pcVar12);
              if (iVar10 == 0) break;
              puVar16 = (undefined8 *)((longlong)(*pcVar12 + -0x30) + (longlong)puVar16 * 10);
              pcVar12 = pcVar12 + 1;
            } while (pcVar12 != pcVar18);
            puStackX_10 = puVar16;
          }
          ppuVar11 = &puStackX_20;
          if (puVar16 < (undefined8 *)0x81) {
            ppuVar11 = &puStackX_10;
          }
          uStack_68 = *ppuVar11;
          puStackX_10 = puVar16;
          uStack_60 = uVar17;
        }
        puVar16 = puVar14;
        if (pcVar12 == pcVar18) break;
        uStack_58 = (undefined4)uStack_68;
        uStack_54 = uStack_68._4_4_;
        uStack_50 = uStack_60;
        uStack_4c = uStack_5c;
        FUN_18063f640(puVar13,*pcVar12,&uStack_58);
        param_2 = pcVar12;
      }
      else {
        if (puVar14 == (undefined8 *)0x0) {
          ppuVar11 = (undefined8 **)FUN_180647b60(&lStack_78);
          lVar9 = lStack_78;
          if (&puStackX_18 != ppuVar11) {
            puVar14 = *ppuVar11;
            *ppuVar11 = (undefined8 *)0x0;
            puStackX_18 = puVar14;
          }
          if (lStack_78 != 0) {
            if (0xf < *(ulonglong *)(lStack_78 + 0x30)) {
              __3_YAXPEAX_Z(*(undefined8 *)(lStack_78 + 0x18));
            }
            *(undefined8 *)(lVar9 + 0x30) = 0xf;
            *(undefined8 *)(lVar9 + 0x28) = 0;
            *(undefined1 *)(lVar9 + 0x18) = 0;
            __3_YAXPEAX_Z(lVar9);
          }
        }
        cVar3 = *param_2;
        puVar16 = puVar14 + 3;
        if (-puVar14[5] - 1 < 2) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
          goto code_r0x000180640a84;
        }
        uVar2 = puVar14[5] + 1;
        if (uVar2 == 0xffffffffffffffff) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
          pcVar8 = (code *)swi(3);
          (*pcVar8)();
          return;
        }
        if ((ulonglong)puVar14[6] < uVar2) {
          FUN_180578230(puVar16,uVar2);
code_r0x000180640986:
          puVar13 = puStackX_8;
          if (uVar2 != 0) goto code_r0x00018064098b;
        }
        else {
          if (uVar2 == 0) {
            puVar14[5] = 0;
            puVar13 = puVar16;
            if (0xf < (ulonglong)puVar14[6]) {
              puVar13 = (undefined8 *)*puVar16;
            }
            *(undefined1 *)puVar13 = 0;
            goto code_r0x000180640986;
          }
code_r0x00018064098b:
          puVar13 = puVar16;
          if (0xf < (ulonglong)puVar14[6]) {
            puVar13 = (undefined8 *)*puVar16;
          }
          *(char *)(puVar14[5] + (longlong)puVar13) = cVar3;
          puVar14[5] = uVar2;
          if (0xf < (ulonglong)puVar14[6]) {
            puVar16 = (undefined8 *)*puVar16;
          }
          *(undefined1 *)(uVar2 + (longlong)puVar16) = 0;
          puVar13 = puStackX_8;
        }
      }
      param_2 = param_2 + 1;
      puVar16 = puVar14;
    } while (param_2 != pcVar18);
    puVar14 = (undefined8 *)0x0;
    if (puVar16 != (undefined8 *)0x0) {
      puVar14 = (undefined8 *)0x0;
      puStackX_18 = (undefined8 *)0x0;
      ppuVar11 = (undefined8 **)param_1[0x10];
      puVar13 = puVar16;
      puStackX_8 = puVar16;
      if ((&puStackX_8 < ppuVar11) && (ppuVar5 = (undefined8 **)*puVar1, ppuVar5 <= &puStackX_8)) {
        if (ppuVar11 == (undefined8 **)param_1[0x11]) {
          FUN_180646220(puVar1);
        }
        puVar16 = (undefined8 *)(*puVar1 + ((longlong)&puStackX_8 - (longlong)ppuVar5 >> 3) * 8);
        puVar6 = (undefined8 *)param_1[0x10];
        if (puVar6 != (undefined8 *)0x0) {
          uVar7 = *puVar16;
          *puVar16 = 0;
          *puVar6 = uVar7;
          puVar13 = puStackX_8;
        }
      }
      else {
        if (ppuVar11 == (undefined8 **)param_1[0x11]) {
          FUN_180646220(puVar1);
        }
        if ((undefined8 *)param_1[0x10] != (undefined8 *)0x0) {
          puVar13 = (undefined8 *)0x0;
          *(undefined8 *)param_1[0x10] = puVar16;
        }
      }
      param_1[0x10] = param_1[0x10] + 8;
      if (puVar13 != (undefined8 *)0x0) {
        (**(code **)*puVar13)(puVar13,1);
      }
    }
  }
code_r0x000180640a84:
  if (puVar14 != (undefined8 *)0x0) {
    if (0xf < (ulonglong)puVar14[6]) {
      __3_YAXPEAX_Z(puVar14[3]);
    }
    puVar14[6] = 0xf;
    puVar14[5] = 0;
    *(undefined1 *)(puVar14 + 3) = 0;
    __3_YAXPEAX_Z(puVar14);
  }
  return;
}

