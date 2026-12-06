
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800f8790(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  longlong *plVar1;
  bool bVar2;
  undefined8 uVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  char *pcVar7;
  longlong *plVar8;
  int iVar9;
  longlong *plVar10;
  longlong lVar11;
  char *pcVar12;
  longlong lVar13;
  int iVar14;
  undefined1 auStack_e8 [32];
  undefined4 local_c8;
  longlong *local_c0;
  char *local_b8;
  int local_a8;
  longlong local_a0;
  longlong *local_98;
  undefined8 local_90;
  undefined8 local_88;
  undefined1 local_80 [16];
  char local_70;
  undefined7 uStack_6f;
  undefined8 local_60;
  ulonglong local_58;
  undefined1 local_50;
  undefined7 uStack_4f;
  undefined8 local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_88 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  pcVar12 = (char *)0x0;
  plVar10 = *(longlong **)(param_1 + 0x40);
  plVar8 = (longlong *)*plVar10;
  local_98 = plVar10;
  local_90 = param_3;
  if (plVar8 != plVar10) {
    do {
      uVar3 = local_90;
      if (plVar8[8] != 0) {
        local_58 = 0xf;
        local_60 = 0;
        local_70 = '\0';
        local_a8 = 1;
        iVar14 = 0;
        local_a0 = 0;
        iVar9 = 1;
        do {
          lVar13 = local_a0;
          if ((-1 < iVar14) && (lVar11 = *(longlong *)(plVar8[8] + 0x10), lVar11 != 0)) {
            iVar9 = *(int *)(lVar11 + 0x30);
            local_a8 = iVar9;
            if (iVar14 < iVar9) {
              pcVar7 = *(char **)(*(longlong *)(lVar11 + 0x38) + 8 + local_a0);
              if (&local_70 != pcVar7) {
                FUN_180006470(&local_70,pcVar7,0,0xffffffffffffffff);
              }
            }
            else {
              iVar6 = -0x1fffffec;
              if (iVar9 == 0) {
                iVar6 = -0x1ffffcec;
              }
              if (iVar6 != 0) goto LAB_1800f8a0b;
            }
            if (local_58 < 0x10) {
              pcVar7 = &local_70;
LAB_1800f88a3:
              pcVar7 = strrchr(pcVar7,0x5f);
              bVar2 = false;
              if (pcVar7 != (char *)0x0) {
                pcVar12 = pcVar7 + 1;
                bVar2 = true;
              }
            }
            else {
              pcVar7 = (char *)CONCAT71(uStack_6f,local_70);
              if (pcVar7 != (char *)0x0) goto LAB_1800f88a3;
              bVar2 = false;
            }
            if (bVar2) {
              local_38 = 0xf;
              local_40 = 0;
              local_50 = 0;
              if (*pcVar12 == '\0') {
                lVar11 = 0;
              }
              else {
                lVar11 = -1;
                do {
                  lVar11 = lVar11 + 1;
                } while (pcVar12[lVar11] != '\0');
              }
              FUN_180006300(&local_50,pcVar12,lVar11);
              FUN_1800fa140(uVar3,local_80);
              if (0xf < local_38) {
                operator_delete((void *)CONCAT71(uStack_4f,local_50));
              }
              if (DAT_1802b22a0 == 0) {
                FUN_1800f4570(plVar8[8],iVar14);
              }
            }
            else {
              cVar5 = FUN_18001dbc0(4);
              if (cVar5 != '\0') {
                pcVar7 = &local_70;
                if (0xf < local_58) {
                  pcVar7 = (char *)CONCAT71(uStack_6f,local_70);
                }
                if ((ulonglong)plVar8[7] < 0x10) {
                  plVar10 = plVar8 + 4;
                }
                else {
                  plVar10 = (longlong *)plVar8[4];
                }
                if ((DAT_1802b2218 & 1) == 0) {
                  DAT_1802b2218 = DAT_1802b2218 | 1;
                  _DAT_1802b2230 = 1;
                  DAT_1802b2238 = 0;
                  DAT_1802b2240 = 0;
                  uRam00000001802b2248 = 0;
                  DAT_1802b2250 = 0;
                  uRam00000001802b2258 = 0;
                  DAT_1802b2260 = 0;
                  uRam00000001802b2268 = 0;
                  _DAT_1802b2270 = 0;
                  atexit(thunk_FUN_18001da80);
                }
                local_c8 = 0x5ef;
                local_c0 = plVar10;
                local_b8 = pcVar7;
                FUN_180015b40(&DAT_1802b2230,4);
                lVar13 = local_a0;
                iVar9 = local_a8;
              }
            }
          }
LAB_1800f8a0b:
          plVar10 = local_98;
          iVar14 = iVar14 + 1;
          local_a0 = lVar13 + 8;
        } while (iVar14 < iVar9);
        if (0xf < local_58) {
          operator_delete((void *)CONCAT71(uStack_6f,local_70));
        }
      }
      if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
        plVar1 = (longlong *)plVar8[2];
        if (*(char *)((longlong)plVar1 + 0x19) == '\0') {
          cVar5 = *(char *)(*plVar1 + 0x19);
          plVar8 = plVar1;
          plVar1 = (longlong *)*plVar1;
          while (cVar5 == '\0') {
            cVar5 = *(char *)(*plVar1 + 0x19);
            plVar8 = plVar1;
            plVar1 = (longlong *)*plVar1;
          }
        }
        else {
          cVar5 = *(char *)(plVar8[1] + 0x19);
          plVar4 = (longlong *)plVar8[1];
          plVar1 = plVar8;
          while ((plVar8 = plVar4, cVar5 == '\0' && (plVar1 == (longlong *)plVar8[2]))) {
            cVar5 = *(char *)(plVar8[1] + 0x19);
            plVar4 = (longlong *)plVar8[1];
            plVar1 = plVar8;
          }
        }
      }
    } while (plVar8 != plVar10);
  }
  return;
}

