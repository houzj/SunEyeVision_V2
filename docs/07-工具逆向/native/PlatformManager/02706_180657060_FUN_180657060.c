
undefined8 FUN_180657060(longlong param_1,undefined8 *param_2,int param_3,undefined8 *param_4)

{
  longlong *plVar1;
  longlong lVar2;
  longlong lVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  longlong *plVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  bool bVar10;
  longlong lStackX_8;
  
  cVar4 = FUN_18057a5b0(2);
  if (cVar4 != '\0') {
    puVar9 = param_4;
    if (0xf < (ulonglong)param_4[3]) {
      puVar9 = (undefined8 *)*param_4;
    }
    puVar8 = param_2;
    if (0xf < (ulonglong)param_2[3]) {
      puVar8 = (undefined8 *)*param_2;
    }
    uVar6 = FUN_18057a310();
    FUN_18057a4b0(uVar6,2,&UNK_1807e54c0,&UNK_1807e5490,0x39d,*(undefined4 *)(param_1 + 0x50),puVar8
                  ,param_3,puVar9);
  }
  lVar2 = param_1 + 0x1d8;
  if (lVar2 != 0) {
    EnterCriticalSection(lVar2);
  }
  lStackX_8 = 0;
  iVar5 = FUN_180656230(param_1,param_2,&lStackX_8);
  lVar3 = lStackX_8;
  if (iVar5 == 0) {
    plVar7 = (longlong *)**(longlong **)(lStackX_8 + 0x30);
    bVar10 = plVar7 == *(longlong **)(lStackX_8 + 0x30);
    while (!bVar10) {
      if ((param_3 == (int)plVar7[2]) && (iVar5 = FUN_1805b2b90(param_4,plVar7 + 3), iVar5 == 0)) {
        *(longlong *)plVar7[1] = *plVar7;
        *(longlong *)(*plVar7 + 8) = plVar7[1];
        plVar1 = (longlong *)(lVar3 + 0x38);
        *plVar1 = *plVar1 + -1;
        if (0xf < (ulonglong)plVar7[6]) {
          __3_YAXPEAX_Z(plVar7[3]);
        }
        plVar7[6] = 0xf;
        plVar7[5] = 0;
        *(undefined1 *)(plVar7 + 3) = 0;
        __3_YAXPEAX_Z(plVar7);
        goto code_r0x000180657234;
      }
      plVar7 = (longlong *)*plVar7;
      bVar10 = plVar7 == (longlong *)*(longlong *)(lVar3 + 0x30);
    }
    cVar4 = FUN_18057a5b0(3);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,3,&UNK_1807e5508,&UNK_1807e5490,0x3b7);
    }
  }
  else {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (undefined8 *)*param_2;
      }
      uVar6 = FUN_18057a310();
      FUN_18057a4b0(uVar6,4,&UNK_1807e52a8,&UNK_1807e5490,0x3a4,*(undefined4 *)(param_1 + 0x50),
                    param_2);
    }
  }
code_r0x000180657234:
  if (lVar2 != 0) {
    LeaveCriticalSection(lVar2);
  }
  return 0;
}

