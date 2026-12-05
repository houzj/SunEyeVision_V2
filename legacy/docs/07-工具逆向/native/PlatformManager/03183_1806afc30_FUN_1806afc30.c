
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

char * FUN_1806afc30(longlong *param_1,undefined8 param_2,undefined8 param_3,undefined4 param_4)

{
  char cVar1;
  int iVar2;
  longlong lVar3;
  longlong lVar4;
  char *pcVar5;
  longlong *plVar6;
  char *pcVar7;
  longlong *plVar8;
  longlong *plVar9;
  
  lVar4 = 0;
  plVar8 = param_1;
  do {
    if (plVar8 == (longlong *)0x0) {
code_r0x0001806afc9d:
      do {
        while( true ) {
          plVar8 = (longlong *)0x0;
          pcVar5 = (char *)FUN_1806ae940(param_2,param_4);
          if (pcVar5 == (char *)0x0) {
            if ((lVar4 != 0) && (*(char *)(lVar4 + 0x50) == '\0')) {
              *(undefined1 *)(lVar4 + 0x50) = 1;
              *(undefined4 *)(lVar4 + 0x54) = 5;
              lVar3 = -1;
              do {
                lVar3 = lVar3 + 1;
              } while (*(char *)(_UNK_1807c8638 + lVar3) != '\0');
              FUN_1806aba90(lVar4 + 0x58);
              *(undefined8 *)(lVar4 + 100) = 0xffffffffffffffff;
            }
            return (char *)0x0;
          }
          if (*pcVar5 == '\0') {
            return pcVar5;
          }
          if (*pcVar5 != '<') break;
          pcVar7 = "</";
          do {
            if (*pcVar7 == '\0') {
              return pcVar5;
            }
          } while (((pcVar5 + -0x1807ecac4)[(longlong)pcVar7] == *pcVar7) &&
                  (pcVar7 = pcVar7 + 1, (pcVar5 + -0x1807ecac4)[(longlong)pcVar7] != '\0'));
          if (*pcVar7 == '\0') {
            return pcVar5;
          }
          plVar8 = (longlong *)FUN_1806af4a0(param_1,pcVar5,param_4);
          if (plVar8 == (longlong *)0x0) {
            return (char *)0x0;
          }
          param_2 = (**(code **)(*plVar8 + 0x10))(plVar8,pcVar5,param_3,param_4);
          FUN_1806ac560(param_1,plVar8);
        }
        plVar6 = (longlong *)__2_YAPEAX_K_Z(0x58);
        plVar9 = plVar8;
        if (plVar6 != (longlong *)0x0) {
          plVar6[1] = -1;
          plVar6[2] = 0;
          plVar6[7] = 0x180879250;
          plVar6[3] = 0;
          *(undefined4 *)(plVar6 + 4) = 4;
          plVar6[5] = 0;
          plVar6[6] = 0;
          plVar6[8] = 0;
          plVar6[9] = 0;
          *plVar6 = (longlong)&UNK_1807ec750;
          FUN_1806aba90(plVar6 + 7,&UNK_1807c90ad,0);
          *(undefined1 *)(plVar6 + 10) = 0;
          plVar9 = plVar6;
        }
        if (plVar9 == (longlong *)0x0) {
          return (char *)0x0;
        }
        param_2 = (**(code **)(*plVar9 + 0x10))(plVar9,pcVar5,param_3,param_4);
        plVar6 = (longlong *)plVar9[7];
        if (*plVar6 != 0) {
          do {
            cVar1 = *(char *)((longlong)(plVar6 + 2) + (longlong)plVar8);
            iVar2 = isspace(cVar1);
            if (((iVar2 == 0) && (cVar1 != '\n')) && (cVar1 != '\r')) {
              FUN_1806ac560(param_1,plVar9);
              goto code_r0x0001806afc9d;
            }
            plVar8 = (longlong *)(ulonglong)((int)plVar8 + 1);
            plVar6 = (longlong *)plVar9[7];
          } while (plVar8 < (longlong *)*plVar6);
        }
        (**(code **)*plVar9)(plVar9,1);
      } while( true );
    }
    lVar3 = (**(code **)(*plVar8 + 0x20))(plVar8);
    if (lVar3 != 0) {
      lVar4 = (**(code **)(*plVar8 + 0x20))(plVar8);
      goto code_r0x0001806afc9d;
    }
    plVar8 = (longlong *)plVar8[3];
  } while( true );
}

