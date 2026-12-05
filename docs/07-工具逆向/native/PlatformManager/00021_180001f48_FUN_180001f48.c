
char * FUN_180001f48(longlong param_1,char *param_2)

{
  longlong lVar1;
  char *pcVar2;
  longlong *plVar3;
  undefined8 uVar4;
  longlong *plVar5;
  char *pcVar6;
  
  pcVar6 = param_2;
  if (*param_2 == '{') {
    *(undefined4 *)(param_1 + 0x18) = 6;
    pcVar2 = (char *)func_0x0001800018d4(param_2 + 1);
    if (*pcVar2 == '}') {
      return pcVar2 + 1;
    }
    plVar3 = (longlong *)FUN_180001128();
    *(longlong **)(param_1 + 0x10) = plVar3;
    pcVar6 = pcRam000000018085d220;
    if (plVar3 != (longlong *)0x0) {
      uVar4 = func_0x0001800018d4(pcVar2);
      uVar4 = FUN_18000154c(plVar3,uVar4);
      pcVar2 = (char *)func_0x0001800018d4(uVar4);
      pcVar6 = pcRam000000018085d220;
      if (pcVar2 != (char *)0x0) {
        lVar1 = plVar3[4];
        plVar3[4] = 0;
        plVar3[7] = lVar1;
        pcVar6 = pcVar2;
        if (*pcVar2 == ':') {
          uVar4 = func_0x0001800018d4(pcVar2 + 1);
          while( true ) {
            uVar4 = FUN_180001dd4(plVar3,uVar4);
            pcVar2 = (char *)func_0x0001800018d4(uVar4);
            pcVar6 = pcRam000000018085d220;
            if (pcVar2 == (char *)0x0) break;
            if (*pcVar2 != ',') {
              if (*pcVar2 != '}') {
                pcRam000000018085d220 = pcVar2;
                return (char *)0x0;
              }
              return pcVar2 + 1;
            }
            plVar5 = (longlong *)FUN_180001128();
            if (plVar5 == (longlong *)0x0) {
              return (char *)0x0;
            }
            *plVar3 = (longlong)plVar5;
            plVar5[1] = (longlong)plVar3;
            uVar4 = func_0x0001800018d4(pcVar2 + 1);
            uVar4 = FUN_18000154c(plVar5,uVar4);
            pcVar6 = (char *)func_0x0001800018d4(uVar4);
            if (pcVar6 == (char *)0x0) {
              return (char *)0x0;
            }
            lVar1 = plVar5[4];
            plVar5[4] = 0;
            plVar5[7] = lVar1;
            if (*pcVar6 != ':') {
              pcRam000000018085d220 = pcVar6;
              return (char *)0x0;
            }
            uVar4 = func_0x0001800018d4(pcVar6 + 1);
            plVar3 = plVar5;
          }
        }
      }
    }
  }
  pcRam000000018085d220 = pcVar6;
  return (char *)0x0;
}

