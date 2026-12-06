
char * FUN_1806b0080(longlong *param_1,undefined8 param_2,longlong *param_3,undefined4 param_4)

{
  ulonglong uVar1;
  ulonglong uVar2;
  longlong *plVar3;
  ulonglong uVar4;
  longlong lVar5;
  undefined1 auVar6 [16];
  longlong lVar7;
  char *pcVar8;
  char *pcVar9;
  undefined8 uVar10;
  longlong *plVar11;
  char *pcVar12;
  
  for (plVar3 = param_1; plVar3 != (longlong *)0x0; plVar3 = (longlong *)plVar3[3]) {
    lVar7 = (**(code **)(*plVar3 + 0x20))(plVar3);
    if (lVar7 != 0) {
      lVar7 = (**(code **)(*plVar3 + 0x20))(plVar3);
      goto code_r0x0001806b00e9;
    }
  }
  lVar7 = 0;
code_r0x0001806b00e9:
  plVar3 = param_1 + 7;
  FUN_1806aba90(plVar3,&UNK_1807c90ad,0);
  pcVar8 = (char *)FUN_1806ae940(param_2,param_4);
  if (param_3 != (longlong *)0x0) {
    FUN_1806ae7f0(param_3,pcVar8,param_4);
    param_1[1] = *param_3;
  }
  pcVar12 = "<!--";
  if ((pcVar8 != (char *)0x0) && (*pcVar8 != '\0')) {
    do {
      if (*pcVar12 == '\0') goto code_r0x0001806b0165;
    } while (((pcVar8 + -0x1807ecabc)[(longlong)pcVar12] == *pcVar12) &&
            (pcVar12 = pcVar12 + 1, (pcVar8 + -0x1807ecabc)[(longlong)pcVar12] != '\0'));
    if (*pcVar12 == '\0') {
code_r0x0001806b0165:
      FUN_1806aba90(plVar3,&UNK_1807c90ad,0);
      pcVar12 = pcVar8 + 4;
      if (pcVar12 == (char *)0x0) {
        return (char *)0x0;
      }
      pcVar8 = pcVar8 + -0x1807ecab0;
      while( true ) {
        pcVar9 = "-->";
        if (*pcVar12 == '\0') {
          return pcVar12;
        }
        do {
          if (*pcVar9 == '\0') goto code_r0x0001806b027e;
        } while ((pcVar8[(longlong)pcVar9] == *pcVar9) &&
                (pcVar9 = pcVar9 + 1, pcVar8[(longlong)pcVar9] != '\0'));
        if (*pcVar9 == '\0') break;
        lVar7 = *(longlong *)*plVar3;
        uVar1 = lVar7 + 1;
        uVar4 = ((longlong *)*plVar3)[1];
        if ((uVar4 < uVar1) && (uVar2 = uVar4 + uVar1, uVar4 < uVar2)) {
          if (uVar2 == 0) {
            plVar11 = (longlong *)0x180879250;
          }
          else {
            auVar6._8_8_ = 0;
            auVar6._0_8_ = uVar2 + 0x1b >> 2;
            uVar10 = SUB168(ZEXT816(4) * auVar6,0);
            if (SUB168(ZEXT816(4) * auVar6,8) != 0) {
              uVar10 = 0xffffffffffffffff;
            }
            plVar11 = (longlong *)func_0x000180745af4(uVar10);
            *plVar11 = lVar7;
            *(undefined1 *)(lVar7 + 0x10 + (longlong)plVar11) = 0;
            plVar11[1] = uVar2;
          }
          func_0x000180746604(plVar11 + 2,(undefined8 *)*plVar3 + 2,*(undefined8 *)*plVar3);
          lVar5 = *plVar3;
          *plVar3 = (longlong)plVar11;
          if (lVar5 != 0x180879250) {
            ___V_YAXPEAX_Z();
          }
        }
        memmove(*plVar3 + *(longlong *)*plVar3 + 0x10,pcVar12);
        *(ulonglong *)*plVar3 = uVar1;
        *(undefined1 *)(lVar7 + 0x11 + *plVar3) = 0;
        pcVar8 = pcVar8 + 1;
        pcVar12 = pcVar12 + 1;
        if (pcVar12 == (char *)0x0) {
          return (char *)0x0;
        }
      }
code_r0x0001806b027e:
      if (*pcVar12 == '\0') {
        return pcVar12;
      }
      return pcVar12 + 3;
    }
  }
  if (lVar7 != 0) {
    FUN_1806af410(lVar7,10,pcVar8,param_3,param_4);
  }
  return (char *)0x0;
}

