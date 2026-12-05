
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805cb0e0(undefined8 param_1,longlong param_2,longlong *param_3)

{
  longlong lVar1;
  longlong *plVar2;
  char cVar3;
  undefined8 uVar4;
  longlong lVar5;
  longlong lVar6;
  longlong lVar7;
  longlong lVar8;
  longlong *plVar9;
  longlong *plVar10;
  longlong lVar11;
  bool bVar12;
  undefined1 auStack_b8 [32];
  undefined4 uStack_98;
  longlong lStack_88;
  undefined8 uStack_80;
  char acStack_78 [64];
  ulonglong uStack_38;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  if (param_2 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_98 = 0x9f9;
      FUN_18057a4b0(uVar4,4,&UNK_1807d3528,&UNK_1807d3558);
    }
  }
  else if (param_3[1] != 0) {
    lStack_88 = FUN_180746068(0x90,0x180878bb9);
    if (lStack_88 == 0) {
      lVar5 = 0;
    }
    else {
      lVar5 = FUN_1806ac7e0(lStack_88,&UNK_1807d3518);
    }
    if (lVar5 == 0) {
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar4 = FUN_18057a310();
        uStack_98 = 0xa07;
        FUN_18057a4b0(uVar4,4,&UNK_1807d3600,&UNK_1807d3558);
      }
    }
    else {
      FUN_1806ac560(param_2,lVar5);
      plVar9 = *(longlong **)*param_3;
      bVar12 = plVar9 == (longlong *)*param_3;
      while (!bVar12) {
        lStack_88 = FUN_180746068(0x90,0x180878bb9);
        if (lStack_88 == 0) {
          lVar6 = 0;
        }
        else {
          lVar6 = FUN_1806ac7e0(lStack_88,&UNK_1807d34e0);
        }
        if (lVar6 == 0) {
          cVar3 = FUN_18057a5b0(4);
          if (cVar3 != '\0') {
            uVar4 = FUN_18057a310();
            uStack_98 = 0xa16;
            FUN_18057a4b0(uVar4,4,&UNK_1807d35b0,&UNK_1807d3558);
          }
          break;
        }
        FUN_1806ac560(lVar5,lVar6);
        FUN_1806aca10(lVar6,&UNK_1807d1d64,(int)plVar9[4]);
        plVar10 = *(longlong **)plVar9[5];
        if (plVar10 != (longlong *)plVar9[5]) {
          do {
            lStack_88 = FUN_180746068(0x90,0x180878bb9);
            if (lStack_88 == 0) {
              lVar7 = 0;
            }
            else {
              lVar7 = FUN_1806ac7e0(lStack_88,&UNK_1807d35ac);
            }
            if (lVar7 == 0) {
              cVar3 = FUN_18057a5b0(4);
              if (cVar3 != '\0') {
                uVar4 = FUN_18057a310();
                uStack_98 = 0xa23;
                FUN_18057a4b0(uVar4,4,&UNK_1807d3588,&UNK_1807d3558);
              }
              goto code_r0x0001805cb3fb;
            }
            lVar11 = plVar10[2];
            lVar8 = FUN_1806adcb0(lVar7 + 0x50,&UNK_1807d1d64);
            if (lVar8 != 0) {
              FUN_1806ae680(acStack_78,0x40,&UNK_1807c90b0,(int)lVar11);
              lVar11 = -1;
              do {
                lVar1 = lVar11 + 1;
                lVar11 = lVar11 + 1;
              } while (acStack_78[lVar1] != '\0');
              FUN_1806aba90(lVar8 + 0x28,acStack_78);
            }
            FUN_1806ac560(lVar6,lVar7);
            plVar10 = (longlong *)*plVar10;
          } while (plVar10 != (longlong *)plVar9[5]);
        }
        if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
          plVar10 = (longlong *)plVar9[2];
          if (*(char *)((longlong)plVar10 + 0x19) == '\0') {
            cVar3 = *(char *)(*plVar10 + 0x19);
            plVar9 = plVar10;
            plVar10 = (longlong *)*plVar10;
            while (cVar3 == '\0') {
              cVar3 = *(char *)(*plVar10 + 0x19);
              plVar9 = plVar10;
              plVar10 = (longlong *)*plVar10;
            }
          }
          else {
            cVar3 = *(char *)(plVar9[1] + 0x19);
            plVar2 = (longlong *)plVar9[1];
            plVar10 = plVar9;
            while ((plVar9 = plVar2, cVar3 == '\0' && (plVar10 == (longlong *)plVar9[2]))) {
              cVar3 = *(char *)(plVar9[1] + 0x19);
              plVar2 = (longlong *)plVar9[1];
              plVar10 = plVar9;
            }
          }
        }
        bVar12 = plVar9 == (longlong *)*param_3;
      }
    }
  }
code_r0x0001805cb3fb:
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_b8);
  return;
}

