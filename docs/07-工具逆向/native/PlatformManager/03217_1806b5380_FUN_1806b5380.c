
undefined8
FUN_1806b5380(undefined8 param_1,longlong param_2,undefined8 *param_3,longlong param_4,
             longlong param_5)

{
  uint *puVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined8 *puVar6;
  longlong *plVar7;
  undefined8 uVar8;
  
  uVar8 = 0xfffffffffffffffe;
  if (((param_2 == 0) || (param_4 == 0)) || (param_5 == 0)) {
    uVar8 = 0xe0000001;
  }
  else {
    cVar2 = FUN_18057a5b0();
    if (cVar2 != '\0') {
      puVar6 = param_3;
      if (0xf < (ulonglong)param_3[3]) {
        puVar6 = (undefined8 *)*param_3;
      }
      uVar4 = FUN_18057a310();
      FUN_18057a4b0(uVar4,0,&UNK_1807ed688,&UNK_1807ed6a0,0x67,puVar6,uVar8);
    }
    plVar7 = *(longlong **)(param_2 + 0x28);
    if (plVar7 == (longlong *)0x0) goto code_r0x0001806b5420;
    do {
      plVar7 = plVar7 + 1;
code_r0x0001806b5420:
      if (*(longlong *)(param_2 + 0x28) == 0) {
        lVar5 = 0;
      }
      else {
        lVar5 = *(longlong *)(param_2 + 0x28) + 8;
      }
      if (plVar7 == (longlong *)(lVar5 + (longlong)*(int *)(param_2 + 0x20) * 8)) {
        lVar5 = FUN_180571630(param_2);
        *(uint *)(lVar5 + 0x10) = *(uint *)(lVar5 + 0x10) | 1;
        puVar6 = *(undefined8 **)(lVar5 + 0x18);
        if (puVar6 == puRam000000018085ce30) {
          FUN_180571410(lVar5 + 0x18,param_3);
        }
        else if (puVar6 != param_3) {
          FUN_180577f30(puVar6,param_3,0,0xffffffffffffffff);
        }
        puVar6 = puRam000000018085ce30;
        *(uint *)(lVar5 + 0x10) = *(uint *)(lVar5 + 0x10) | 2;
        if (*(undefined8 **)(lVar5 + 0x20) == puVar6) {
          FUN_180571410(lVar5 + 0x20);
        }
        FUN_180577de0(*(undefined8 *)(lVar5 + 0x20),param_4,param_5);
        return 0;
      }
      iVar3 = FUN_1805b2b90(param_3,*(undefined8 *)(*plVar7 + 0x18));
    } while (iVar3 != 0);
    lVar5 = *plVar7;
    puVar1 = (uint *)(lVar5 + 0x10);
    *puVar1 = *puVar1 | 2;
    puVar6 = (undefined8 *)(lVar5 + 0x20);
    if ((undefined8 *)*puVar6 == puRam000000018085ce30) {
      FUN_180571410(puVar6);
    }
    FUN_180577de0(*puVar6,param_4,param_5);
    uVar8 = 0;
  }
  return uVar8;
}

