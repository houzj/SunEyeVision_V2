
byte * FUN_1806aedb0(byte *param_1,longlong *param_2,char param_3,longlong param_4,int param_5,
                    int param_6)

{
  ulonglong uVar1;
  byte bVar2;
  ulonglong uVar3;
  undefined1 auVar4 [16];
  bool bVar5;
  char cVar6;
  int iVar7;
  longlong *plVar8;
  undefined8 uVar9;
  longlong lVar10;
  byte *pbVar11;
  int iVar12;
  int iVar13;
  ulonglong uVar14;
  uint auStackX_18 [2];
  longlong lStackX_20;
  
  lStackX_20 = param_4;
  FUN_1806aba90(param_2,&UNK_1807c90ad,0,param_4,0xfffffffffffffffe);
  iVar13 = param_6;
  if (param_3 == '\0') {
    while (param_1 != (byte *)0x0) {
      if (*param_1 == 0) goto code_r0x0001806af12d;
      cVar6 = FUN_1806aece0(param_1,param_4,0,iVar13);
      if (cVar6 != '\0') goto code_r0x0001806af111;
      auStackX_18[0] = 0;
      if (iVar13 == 1) {
        iVar7 = *(int *)(&UNK_1807c8690 + (ulonglong)*param_1 * 4);
        param_5 = iVar7;
        if (iVar7 == 1) goto code_r0x0001806af019;
        if (iVar7 == 0) {
          param_1 = (byte *)0x0;
        }
        else {
          iVar12 = 0;
          if (*param_1 != 0) {
            pbVar11 = param_1;
            do {
              if (iVar7 <= iVar12) break;
              pbVar11[(longlong)auStackX_18 - (longlong)param_1] = *pbVar11;
              iVar12 = iVar12 + 1;
              pbVar11 = pbVar11 + 1;
            } while (*pbVar11 != 0);
          }
          param_1 = param_1 + iVar7;
        }
      }
      else {
        param_5 = 1;
code_r0x0001806af019:
        if (*param_1 == 0x26) {
          param_1 = (byte *)FUN_1806aeaf0(param_1,auStackX_18,&param_5,iVar13);
          iVar7 = param_5;
        }
        else {
          auStackX_18[0] = (uint)*param_1;
          param_1 = param_1 + 1;
          iVar7 = param_5;
        }
      }
      lVar10 = *(longlong *)*param_2;
      uVar3 = lVar10 + iVar7;
      uVar14 = ((longlong *)*param_2)[1];
      if ((uVar14 < uVar3) && (uVar1 = uVar14 + uVar3, param_4 = lStackX_20, uVar14 < uVar1)) {
        plVar8 = (longlong *)0x180879250;
        if (uVar1 != 0) {
          auVar4._8_8_ = 0;
          auVar4._0_8_ = uVar1 + 0x1b >> 2;
          uVar9 = SUB168(ZEXT816(4) * auVar4,0);
          if (SUB168(ZEXT816(4) * auVar4,8) != 0) {
            uVar9 = 0xffffffffffffffff;
          }
          plVar8 = (longlong *)func_0x000180745af4(uVar9);
          *plVar8 = lVar10;
          *(undefined1 *)(lVar10 + 0x10 + (longlong)plVar8) = 0;
          plVar8[1] = uVar1;
        }
        func_0x000180746604(plVar8 + 2,(undefined8 *)*param_2 + 2,*(undefined8 *)*param_2);
        lVar10 = *param_2;
        *param_2 = (longlong)plVar8;
        param_4 = lStackX_20;
        iVar13 = param_6;
        if (lVar10 != 0x180879250) {
          ___V_YAXPEAX_Z();
          param_4 = lStackX_20;
          iVar13 = param_6;
        }
      }
      memmove(*param_2 + *(longlong *)*param_2 + 0x10,auStackX_18);
      *(ulonglong *)*param_2 = uVar3;
      *(undefined1 *)(*param_2 + 0x10 + uVar3) = 0;
    }
  }
  else {
    bVar5 = false;
    param_1 = (byte *)FUN_1806ae940(param_1,param_6);
    while (param_1 != (byte *)0x0) {
      if (*param_1 == 0) goto code_r0x0001806af12d;
      cVar6 = FUN_1806aece0(param_1,param_4,0,iVar13);
      if (cVar6 != '\0') goto code_r0x0001806af111;
      bVar2 = *param_1;
      if ((((bVar2 == 0xd) || (bVar2 == 10)) || (iVar7 = isspace(bVar2), iVar7 != 0)) ||
         ((bVar2 == 10 || (bVar2 == 0xd)))) {
        param_1 = param_1 + 1;
        bVar5 = true;
      }
      else {
        if (bVar5) {
          FUN_1806abbf0(param_2);
        }
        bVar5 = false;
        auStackX_18[0] = 0;
        if (iVar13 == 1) {
          iVar7 = *(int *)(&UNK_1807c8690 + (ulonglong)*param_1 * 4);
          param_5 = iVar7;
          if (iVar7 == 1) goto code_r0x0001806aeee6;
          if (iVar7 != 0) {
            iVar12 = 0;
            if (*param_1 != 0) {
              pbVar11 = param_1;
              do {
                if (iVar7 <= iVar12) break;
                pbVar11[(longlong)auStackX_18 - (longlong)param_1] = *pbVar11;
                iVar12 = iVar12 + 1;
                pbVar11 = pbVar11 + 1;
              } while (*pbVar11 != 0);
            }
            param_1 = param_1 + iVar7;
            goto code_r0x0001806aef07;
          }
          param_1 = (byte *)0x0;
code_r0x0001806aef0d:
          uVar14 = *(longlong *)*param_2 + (longlong)iVar7;
          uVar3 = ((longlong *)*param_2)[1];
          if (uVar3 < uVar14) {
            FUN_1806ab9e0(param_2,uVar3 + uVar14);
          }
          memmove(*param_2 + *(longlong *)*param_2 + 0x10,auStackX_18);
          *(ulonglong *)*param_2 = uVar14;
          *(undefined1 *)(*param_2 + 0x10 + uVar14) = 0;
          param_4 = lStackX_20;
        }
        else {
          param_5 = 1;
code_r0x0001806aeee6:
          if (*param_1 == 0x26) {
            param_1 = (byte *)FUN_1806aeaf0(param_1,auStackX_18,&param_5,iVar13);
            iVar7 = param_5;
code_r0x0001806aef07:
            if (iVar7 != 1) goto code_r0x0001806aef0d;
          }
          else {
            auStackX_18[0] = (uint)*param_1;
            param_1 = param_1 + 1;
          }
          FUN_1806abbf0(param_2,(undefined1)auStackX_18[0]);
        }
      }
    }
  }
  return (byte *)0x0;
code_r0x0001806af111:
  if (*param_1 != 0) {
    lVar10 = -1;
    do {
      lVar10 = lVar10 + 1;
    } while (*(char *)(param_4 + lVar10) != '\0');
    param_1 = param_1 + lVar10;
  }
code_r0x0001806af12d:
  if (param_1 == (byte *)0x0) {
    return (byte *)0x0;
  }
  if (*param_1 == 0) {
    return (byte *)0x0;
  }
  return param_1;
}

