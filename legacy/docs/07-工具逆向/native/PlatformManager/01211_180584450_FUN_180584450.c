
void FUN_180584450(undefined8 *param_1,longlong *param_2)

{
  ulonglong uVar1;
  char *pcVar2;
  char *pcVar3;
  undefined8 *puVar4;
  bool bVar5;
  undefined4 uVar6;
  char *pcVar7;
  longlong *plVar8;
  longlong lVar9;
  longlong *plStackX_8;
  longlong *plStackX_10;
  undefined1 auStackX_18 [8];
  longlong lStack_58;
  longlong lStack_50;
  longlong lStack_48;
  longlong *plStack_40;
  
  pcVar3 = (char *)*param_1;
  pcVar2 = pcVar3 + param_1[1];
  plStackX_8 = param_2;
  do {
    if (pcVar3 == pcVar2) {
      return;
    }
    pcVar7 = pcVar3;
    if (*pcVar3 != '{') {
      pcVar7 = (char *)memchr(pcVar3,0x7b,(longlong)pcVar2 - (longlong)pcVar3);
      if (pcVar7 == (char *)0x0) {
        if (pcVar3 == pcVar2) {
          return;
        }
        FUN_1805847c0(&plStackX_8,pcVar3,pcVar2);
        return;
      }
      if (pcVar3 != pcVar7) {
        FUN_1805847c0(&plStackX_8,pcVar3,pcVar7);
      }
    }
    pcVar7 = pcVar7 + 1;
    if (pcVar7 == pcVar2) goto code_r0x000180584682;
    if (*pcVar7 == '}') {
      uVar6 = FUN_180585040(param_2);
      FUN_180584bf0(param_2,&lStack_58,uVar6);
      param_2[9] = lStack_58;
      param_2[10] = lStack_50;
      param_2[0xb] = lStack_48;
      lVar9 = (longlong)pcVar7 - *param_2;
      *param_2 = *param_2 + lVar9;
      param_2[1] = param_2[1] - lVar9;
      switch((int)param_2[0xb]) {
      default:
        bVar5 = false;
        break;
      case 0xd:
        (*(code *)param_2[10])(param_2[9],param_2);
        bVar5 = true;
      }
      if (!bVar5) {
        lStack_58 = param_2[3];
        lStack_50 = param_2[6];
        lStack_48 = 0;
        plStack_40 = param_2;
        plVar8 = (longlong *)FUN_1805850d0(auStackX_18,&lStack_58,param_2 + 9);
        param_2[3] = *plVar8;
      }
    }
    else if (*pcVar7 == '{') {
      puVar4 = (undefined8 *)param_2[3];
      lVar9 = puVar4[2];
      uVar1 = lVar9 + 1;
      if ((ulonglong)puVar4[3] < uVar1) {
        (**(code **)*puVar4)(puVar4,uVar1);
      }
      puVar4[2] = uVar1;
      memmove(lVar9 + puVar4[1],pcVar7,1);
      param_2[3] = (longlong)puVar4;
    }
    else {
      plStackX_10 = param_2;
      pcVar7 = (char *)FUN_180584d50(pcVar7,pcVar2,&plStackX_10);
      if (pcVar7 == pcVar2) {
code_r0x000180584682:
        FUN_180579f60();
        return;
      }
      if (*pcVar7 == '}') {
        FUN_180584970(param_2,pcVar7);
      }
      else if (((*pcVar7 != ':') ||
               (pcVar7 = (char *)FUN_180584a40(param_2,pcVar7 + 1,pcVar2), pcVar7 == pcVar2)) ||
              (*pcVar7 != '}')) goto code_r0x000180584682;
    }
    pcVar3 = pcVar7 + 1;
  } while( true );
}

