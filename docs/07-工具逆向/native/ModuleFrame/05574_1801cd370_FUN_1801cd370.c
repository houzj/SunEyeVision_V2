
ulonglong * FUN_1801cd370(ulonglong *param_1,longlong *param_2,longlong *param_3)

{
  longlong *plVar1;
  longlong lVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong lVar7;
  longlong lVar8;
  int iVar9;
  longlong *plVar10;
  
  plVar3 = param_2 + (((longlong)param_3 - (longlong)param_2 >> 3) -
                      ((longlong)param_3 - (longlong)param_2 >> 0x3f) >> 1);
  FUN_1801cc8a0(param_2,plVar3,param_3 + -1);
  plVar5 = plVar3 + 1;
  if (param_2 < plVar3) {
    while( true ) {
      lVar8 = plVar3[-1];
      lVar7 = *plVar3;
      plVar1 = plVar3 + -1;
      if (*(char *)(lVar8 + 0x44) == '\0') {
        lVar2 = lVar8 - *(longlong *)(*(longlong *)(lVar8 + 0x50) + 0x30);
        lVar2 = lVar2 / 0x12 + (lVar2 >> 0x3f);
        iVar9 = (int)(lVar2 >> 3) - (int)(lVar2 >> 0x3f);
      }
      else {
        if (*(longlong *)(lVar8 + 0x60) == 0) {
          lVar2 = *(longlong *)(*(longlong *)(lVar8 + 0x30) + 0x88);
        }
        else {
          lVar2 = *(longlong *)(*(longlong *)(lVar8 + 0x60) + 0x80);
        }
        iVar9 = (int)((lVar8 - lVar2) / 0x90);
      }
      if (*(char *)(lVar7 + 0x44) == '\0') {
        lVar2 = lVar7 - *(longlong *)(*(longlong *)(lVar7 + 0x50) + 0x30);
      }
      else if (*(longlong *)(lVar7 + 0x60) == 0) {
        lVar2 = lVar7 - *(longlong *)(*(longlong *)(lVar7 + 0x30) + 0x88);
      }
      else {
        lVar2 = lVar7 - *(longlong *)(*(longlong *)(lVar7 + 0x60) + 0x80);
      }
      if (iVar9 < (int)(lVar2 / 0x90)) break;
      if (*(char *)(lVar7 + 0x44) == '\0') {
        lVar7 = lVar7 - *(longlong *)(*(longlong *)(lVar7 + 0x50) + 0x30);
        lVar7 = lVar7 / 0x12 + (lVar7 >> 0x3f);
        iVar9 = (int)(lVar7 >> 3) - (int)(lVar7 >> 0x3f);
      }
      else {
        if (*(longlong *)(lVar7 + 0x60) == 0) {
          lVar2 = *(longlong *)(*(longlong *)(lVar7 + 0x30) + 0x88);
        }
        else {
          lVar2 = *(longlong *)(*(longlong *)(lVar7 + 0x60) + 0x80);
        }
        iVar9 = (int)((lVar7 - lVar2) / 0x90);
      }
      if (*(char *)(lVar8 + 0x44) == '\0') {
        lVar8 = lVar8 - *(longlong *)(*(longlong *)(lVar8 + 0x50) + 0x30);
      }
      else if (*(longlong *)(lVar8 + 0x60) == 0) {
        lVar8 = lVar8 - *(longlong *)(*(longlong *)(lVar8 + 0x30) + 0x88);
      }
      else {
        lVar8 = lVar8 - *(longlong *)(*(longlong *)(lVar8 + 0x60) + 0x80);
      }
      if ((iVar9 < (int)(lVar8 / 0x90)) || (plVar3 = plVar1, plVar1 <= param_2)) break;
    }
  }
  plVar1 = plVar5;
  plVar4 = plVar3;
  if (plVar5 < param_3) {
    lVar8 = *plVar3;
    while( true ) {
      lVar7 = *plVar5;
      if (*(char *)(lVar7 + 0x44) == '\0') {
        lVar2 = lVar7 - *(longlong *)(*(longlong *)(lVar7 + 0x50) + 0x30);
        lVar2 = lVar2 / 0x12 + (lVar2 >> 0x3f);
        iVar9 = (int)(lVar2 >> 3) - (int)(lVar2 >> 0x3f);
      }
      else {
        if (*(longlong *)(lVar7 + 0x60) == 0) {
          lVar2 = *(longlong *)(*(longlong *)(lVar7 + 0x30) + 0x88);
        }
        else {
          lVar2 = *(longlong *)(*(longlong *)(lVar7 + 0x60) + 0x80);
        }
        iVar9 = (int)((lVar7 - lVar2) / 0x90);
      }
      if (*(char *)(lVar8 + 0x44) == '\0') {
        lVar2 = lVar8 - *(longlong *)(*(longlong *)(lVar8 + 0x50) + 0x30);
      }
      else if (*(longlong *)(lVar8 + 0x60) == 0) {
        lVar2 = lVar8 - *(longlong *)(*(longlong *)(lVar8 + 0x30) + 0x88);
      }
      else {
        lVar2 = lVar8 - *(longlong *)(*(longlong *)(lVar8 + 0x60) + 0x80);
      }
      plVar1 = plVar5;
      if (iVar9 < (int)(lVar2 / 0x90)) break;
      if (*(char *)(lVar8 + 0x44) == '\0') {
        lVar2 = lVar8 - *(longlong *)(*(longlong *)(lVar8 + 0x50) + 0x30);
        lVar2 = lVar2 / 0x12 + (lVar2 >> 0x3f);
        iVar9 = (int)(lVar2 >> 3) - (int)(lVar2 >> 0x3f);
      }
      else {
        if (*(longlong *)(lVar8 + 0x60) == 0) {
          lVar2 = *(longlong *)(*(longlong *)(lVar8 + 0x30) + 0x88);
        }
        else {
          lVar2 = *(longlong *)(*(longlong *)(lVar8 + 0x60) + 0x80);
        }
        iVar9 = (int)((lVar8 - lVar2) / 0x90);
      }
      if (*(char *)(lVar7 + 0x44) == '\0') {
        lVar7 = lVar7 - *(longlong *)(*(longlong *)(lVar7 + 0x50) + 0x30);
      }
      else if (*(longlong *)(lVar7 + 0x60) == 0) {
        lVar7 = lVar7 - *(longlong *)(*(longlong *)(lVar7 + 0x30) + 0x88);
      }
      else {
        lVar7 = lVar7 - *(longlong *)(*(longlong *)(lVar7 + 0x60) + 0x80);
      }
      if ((iVar9 < (int)(lVar7 / 0x90)) || (plVar5 = plVar5 + 1, plVar1 = plVar5, param_3 <= plVar5)
         ) break;
    }
  }
joined_r0x0001801cd6b5:
  do {
    plVar10 = plVar3;
    if (param_3 <= plVar1) {
joined_r0x0001801cd838:
      for (; param_2 < plVar3; plVar3 = plVar3 + -1) {
        plVar10 = plVar10 + -1;
        lVar8 = *plVar10;
        lVar7 = *plVar4;
        if (*(char *)(lVar8 + 0x44) == '\0') {
          lVar2 = lVar8 - *(longlong *)(*(longlong *)(lVar8 + 0x50) + 0x30);
          lVar2 = lVar2 / 0x12 + (lVar2 >> 0x3f);
          iVar9 = (int)(lVar2 >> 3) - (int)(lVar2 >> 0x3f);
        }
        else {
          if (*(longlong *)(lVar8 + 0x60) == 0) {
            lVar2 = *(longlong *)(*(longlong *)(lVar8 + 0x30) + 0x88);
          }
          else {
            lVar2 = *(longlong *)(*(longlong *)(lVar8 + 0x60) + 0x80);
          }
          iVar9 = (int)((lVar8 - lVar2) / 0x90);
        }
        if (*(char *)(lVar7 + 0x44) == '\0') {
          lVar2 = lVar7 - *(longlong *)(*(longlong *)(lVar7 + 0x50) + 0x30);
        }
        else if (*(longlong *)(lVar7 + 0x60) == 0) {
          lVar2 = lVar7 - *(longlong *)(*(longlong *)(lVar7 + 0x30) + 0x88);
        }
        else {
          lVar2 = lVar7 - *(longlong *)(*(longlong *)(lVar7 + 0x60) + 0x80);
        }
        if ((int)(lVar2 / 0x90) <= iVar9) {
          if (*(char *)(lVar7 + 0x44) == '\0') {
            lVar7 = lVar7 - *(longlong *)(*(longlong *)(lVar7 + 0x50) + 0x30);
            lVar7 = lVar7 / 0x12 + (lVar7 >> 0x3f);
            iVar9 = (int)(lVar7 >> 3) - (int)(lVar7 >> 0x3f);
          }
          else {
            if (*(longlong *)(lVar7 + 0x60) == 0) {
              lVar2 = *(longlong *)(*(longlong *)(lVar7 + 0x30) + 0x88);
            }
            else {
              lVar2 = *(longlong *)(*(longlong *)(lVar7 + 0x60) + 0x80);
            }
            iVar9 = (int)((lVar7 - lVar2) / 0x90);
          }
          if (*(char *)(lVar8 + 0x44) == '\0') {
            lVar7 = lVar8 - *(longlong *)(*(longlong *)(lVar8 + 0x50) + 0x30);
          }
          else if (*(longlong *)(lVar8 + 0x60) == 0) {
            lVar7 = lVar8 - *(longlong *)(*(longlong *)(lVar8 + 0x30) + 0x88);
          }
          else {
            lVar7 = lVar8 - *(longlong *)(*(longlong *)(lVar8 + 0x60) + 0x80);
          }
          if (iVar9 < (int)(lVar7 / 0x90)) break;
          plVar4 = plVar4 + -1;
          if (plVar4 != plVar10) {
            lVar7 = *plVar4;
            *plVar4 = lVar8;
            *plVar10 = lVar7;
          }
        }
      }
      if (plVar3 == param_2) {
        if (plVar1 == param_3) {
          *param_1 = (ulonglong)plVar4;
          param_1[1] = (ulonglong)plVar5;
          return param_1;
        }
        if (plVar5 != plVar1) {
          lVar8 = *plVar4;
          *plVar4 = *plVar5;
          *plVar5 = lVar8;
        }
        plVar5 = plVar5 + 1;
        lVar8 = *plVar4;
        *plVar4 = *plVar1;
        *plVar1 = lVar8;
        plVar1 = plVar1 + 1;
        plVar4 = plVar4 + 1;
      }
      else {
        plVar3 = plVar3 + -1;
        if (plVar1 == param_3) {
          plVar4 = plVar4 + -1;
          if (plVar3 != plVar4) {
            lVar8 = *plVar3;
            *plVar3 = *plVar4;
            *plVar4 = lVar8;
          }
          plVar10 = plVar5 + -1;
          lVar8 = *plVar4;
          plVar5 = plVar5 + -1;
          *plVar4 = *plVar10;
          *plVar5 = lVar8;
        }
        else {
          lVar8 = *plVar1;
          *plVar1 = *plVar3;
          *plVar3 = lVar8;
          plVar1 = plVar1 + 1;
        }
      }
      goto joined_r0x0001801cd6b5;
    }
    lVar8 = *plVar4;
    lVar7 = *plVar1;
    if (*(char *)(lVar8 + 0x44) == '\0') {
      lVar2 = lVar8 - *(longlong *)(*(longlong *)(lVar8 + 0x50) + 0x30);
      lVar2 = lVar2 / 0x12 + (lVar2 >> 0x3f);
      iVar9 = (int)(lVar2 >> 3) - (int)(lVar2 >> 0x3f);
    }
    else {
      if (*(longlong *)(lVar8 + 0x60) == 0) {
        lVar2 = *(longlong *)(*(longlong *)(lVar8 + 0x30) + 0x88);
      }
      else {
        lVar2 = *(longlong *)(*(longlong *)(lVar8 + 0x60) + 0x80);
      }
      iVar9 = (int)((lVar8 - lVar2) / 0x90);
    }
    if (*(char *)(lVar7 + 0x44) == '\0') {
      lVar2 = lVar7 - *(longlong *)(*(longlong *)(lVar7 + 0x50) + 0x30);
    }
    else if (*(longlong *)(lVar7 + 0x60) == 0) {
      lVar2 = lVar7 - *(longlong *)(*(longlong *)(lVar7 + 0x30) + 0x88);
    }
    else {
      lVar2 = lVar7 - *(longlong *)(*(longlong *)(lVar7 + 0x60) + 0x80);
    }
    plVar6 = plVar5;
    if ((int)(lVar2 / 0x90) <= iVar9) {
      if (*(char *)(lVar7 + 0x44) == '\0') {
        lVar2 = lVar7 - *(longlong *)(*(longlong *)(lVar7 + 0x50) + 0x30);
        lVar2 = lVar2 / 0x12 + (lVar2 >> 0x3f);
        iVar9 = (int)(lVar2 >> 3) - (int)(lVar2 >> 0x3f);
      }
      else {
        if (*(longlong *)(lVar7 + 0x60) == 0) {
          lVar2 = *(longlong *)(*(longlong *)(lVar7 + 0x30) + 0x88);
        }
        else {
          lVar2 = *(longlong *)(*(longlong *)(lVar7 + 0x60) + 0x80);
        }
        iVar9 = (int)((lVar7 - lVar2) / 0x90);
      }
      if (*(char *)(lVar8 + 0x44) == '\0') {
        lVar8 = lVar8 - *(longlong *)(*(longlong *)(lVar8 + 0x50) + 0x30);
      }
      else if (*(longlong *)(lVar8 + 0x60) == 0) {
        lVar8 = lVar8 - *(longlong *)(*(longlong *)(lVar8 + 0x30) + 0x88);
      }
      else {
        lVar8 = lVar8 - *(longlong *)(*(longlong *)(lVar8 + 0x60) + 0x80);
      }
      if (iVar9 < (int)(lVar8 / 0x90)) goto joined_r0x0001801cd838;
      plVar6 = plVar5 + 1;
      if (plVar5 != plVar1) {
        lVar8 = *plVar5;
        *plVar5 = lVar7;
        *plVar1 = lVar8;
      }
    }
    plVar5 = plVar6;
    plVar1 = plVar1 + 1;
  } while( true );
}

