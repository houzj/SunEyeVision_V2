
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

char * FUN_1806af750(longlong *param_1,undefined8 param_2,longlong *param_3,undefined4 param_4)

{
  ulonglong uVar1;
  ulonglong uVar2;
  char cVar3;
  char cVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  longlong *plVar7;
  undefined1 auVar8 [16];
  char *pcVar9;
  longlong lVar10;
  longlong lVar11;
  undefined8 uVar12;
  ulonglong *puVar13;
  ulonglong *puVar14;
  char *pcVar15;
  longlong *plVar16;
  char *pcVar17;
  char *pcVar18;
  char *pcVar19;
  
  pcVar9 = (char *)FUN_1806ae940(param_2,param_4);
  lVar11 = 0;
  for (plVar16 = param_1; plVar16 != (longlong *)0x0; plVar16 = (longlong *)plVar16[3]) {
    lVar10 = (**(code **)(*plVar16 + 0x20))(plVar16);
    if (lVar10 != 0) {
      lVar11 = (**(code **)(*plVar16 + 0x20))(plVar16);
      break;
    }
  }
  if ((pcVar9 == (char *)0x0) || (*pcVar9 == '\0')) {
    if ((lVar11 != 0) && (*(char *)(lVar11 + 0x50) == '\0')) {
      *(undefined1 *)(lVar11 + 0x50) = 1;
      *(undefined4 *)(lVar11 + 0x54) = 3;
      lVar10 = -1;
      do {
        lVar10 = lVar10 + 1;
      } while (*(char *)(_UNK_1807c8628 + lVar10) != '\0');
      FUN_1806aba90(lVar11 + 0x58);
      *(undefined4 *)(lVar11 + 0x68) = 0xffffffff;
      *(undefined4 *)(lVar11 + 100) = 0xffffffff;
    }
  }
  else {
    if (param_3 != (longlong *)0x0) {
      FUN_1806ae7f0(param_3,pcVar9,param_4);
      param_1[1] = *param_3;
    }
    if (*pcVar9 == '<') {
      uVar12 = FUN_1806ae940(pcVar9 + 1,param_4);
      pcVar9 = (char *)FUN_1806aea20(uVar12,param_1 + 7);
      if ((pcVar9 != (char *)0x0) && (*pcVar9 != '\0')) {
        uVar12 = SUB168(ZEXT816(4) * ZEXT816(7),0);
        if (SUB168(ZEXT816(4) * ZEXT816(7),8) != 0) {
          uVar12 = 0xffffffffffffffff;
        }
        puVar13 = (ulonglong *)func_0x000180745af4(uVar12);
        *puVar13 = 2;
        *(undefined1 *)((longlong)puVar13 + 0x12) = 0;
        puVar13[1] = 2;
        func_0x000180746604(puVar13 + 2,&UNK_1807ecac4,*puVar13);
        plVar16 = (longlong *)param_1[7];
        lVar10 = *plVar16;
        uVar5 = *puVar13;
        uVar1 = uVar5 + lVar10;
        uVar6 = puVar13[1];
        puVar14 = puVar13;
        if ((uVar6 < uVar1) && (uVar2 = uVar6 + uVar1, uVar6 < uVar2)) {
          if (uVar2 == 0) {
            puVar14 = (ulonglong *)0x180879250;
          }
          else {
            auVar8._8_8_ = 0;
            auVar8._0_8_ = uVar2 + 0x1b >> 2;
            uVar12 = SUB168(ZEXT816(4) * auVar8,0);
            if (SUB168(ZEXT816(4) * auVar8,8) != 0) {
              uVar12 = 0xffffffffffffffff;
            }
            puVar14 = (ulonglong *)func_0x000180745af4(uVar12);
            *puVar14 = uVar5;
            *(undefined1 *)(uVar5 + 0x10 + (longlong)puVar14) = 0;
            puVar14[1] = uVar2;
          }
          func_0x000180746604(puVar14 + 2,puVar13 + 2,*puVar13);
          if (puVar13 != (ulonglong *)0x180879250) {
            ___V_YAXPEAX_Z();
          }
        }
        pcVar18 = (char *)0x0;
        memmove((longlong)puVar14 + *puVar14 + 0x10,plVar16 + 2,lVar10);
        *puVar14 = uVar1;
        *(undefined1 *)(uVar1 + 0x10 + (longlong)puVar14) = 0;
        while (pcVar19 = pcVar9, *pcVar9 != '\0') {
          pcVar15 = (char *)FUN_1806ae940(pcVar9,param_4);
          pcVar19 = pcVar18;
          if ((pcVar15 == (char *)0x0) || (cVar3 = *pcVar15, cVar3 == '\0')) {
            if (lVar11 != 0) {
              uVar12 = 6;
code_r0x0001806afb91:
              FUN_1806af410(lVar11,uVar12,pcVar9,param_3,param_4);
            }
            break;
          }
          if (cVar3 == '/') {
            if (pcVar15[1] == '>') {
              pcVar19 = pcVar15 + 2;
            }
            else if (lVar11 != 0) {
              pcVar9 = pcVar15 + 1;
              uVar12 = 7;
              goto code_r0x0001806afb91;
            }
            break;
          }
          if (cVar3 == '>') {
            pcVar9 = (char *)FUN_1806afc30(param_1,pcVar15 + 1,param_3,param_4);
            if ((pcVar9 == (char *)0x0) || (*pcVar9 == '\0')) goto code_r0x0001806afb0a;
            puVar13 = puVar14 + 2;
            lVar10 = (longlong)pcVar9 - (longlong)puVar13;
            goto code_r0x0001806afaf0;
          }
          plVar16 = (longlong *)__2_YAPEAX_K_Z(0x40);
          if (plVar16 == (longlong *)0x0) break;
          *(undefined4 *)((longlong)plVar16 + 0xc) = 0xffffffff;
          *(undefined4 *)(plVar16 + 1) = 0xffffffff;
          plVar16[2] = 0;
          *plVar16 = (longlong)&UNK_1807ec7e0;
          plVar16[4] = 0x180879250;
          plVar16[5] = 0x180879250;
          plVar16[7] = 0;
          plVar16[6] = 0;
          plVar16[3] = lVar11;
          pcVar9 = (char *)(**(code **)(*plVar16 + 0x10))(plVar16,pcVar15,param_3,param_4);
          if ((pcVar9 == (char *)0x0) || (*pcVar9 == '\0')) {
code_r0x0001806afa8d:
            if (lVar11 != 0) {
              FUN_1806af410(lVar11,3,pcVar15,param_3,param_4);
            }
            (**(code **)*plVar16)(plVar16,1);
            break;
          }
          for (plVar7 = (longlong *)param_1[0x11]; plVar7 != param_1 + 10;
              plVar7 = (longlong *)plVar7[7]) {
            pcVar17 = (char *)(plVar7[4] + 0x10);
            lVar10 = (plVar16[4] + 0x10) - (longlong)pcVar17;
            do {
              cVar3 = *pcVar17;
              cVar4 = pcVar17[lVar10];
              if (cVar3 != cVar4) break;
              pcVar17 = pcVar17 + 1;
            } while (cVar4 != '\0');
            if (cVar3 == cVar4) goto code_r0x0001806afa8d;
          }
          plVar16[7] = (longlong)(param_1 + 10);
          plVar16[6] = param_1[0x10];
          *(longlong **)(param_1[0x10] + 0x38) = plVar16;
          param_1[0x10] = (longlong)plVar16;
        }
        goto code_r0x0001806afba6;
      }
      if (lVar11 != 0) {
        FUN_1806af410(lVar11,4,uVar12,param_3,param_4);
      }
    }
    else if (lVar11 != 0) {
      FUN_1806af410(lVar11,3,pcVar9,param_3,param_4);
    }
  }
  return (char *)0x0;
  while ((*(char *)((longlong)puVar13 + lVar10) == (char)*puVar13 &&
         (puVar13 = (ulonglong *)((longlong)puVar13 + 1),
         *(char *)((longlong)puVar13 + lVar10) != '\0'))) {
code_r0x0001806afaf0:
    if ((char)*puVar13 == '\0') goto code_r0x0001806afb2a;
  }
  if ((char)*puVar13 == '\0') {
code_r0x0001806afb2a:
    pcVar9 = (char *)FUN_1806ae940(pcVar9 + *puVar14,param_4);
    if ((pcVar9 == (char *)0x0) || (*pcVar9 != '>')) {
      if (lVar11 != 0) {
        FUN_1806af410(lVar11,8,pcVar9,param_3,param_4);
      }
    }
    else {
      pcVar19 = pcVar9 + 1;
    }
  }
  else {
code_r0x0001806afb0a:
    if (lVar11 != 0) {
      FUN_1806af410(lVar11,8,pcVar9,param_3,param_4);
    }
  }
code_r0x0001806afba6:
  if (puVar14 != (ulonglong *)0x180879250) {
    ___V_YAXPEAX_Z(puVar14);
  }
  return pcVar19;
}

