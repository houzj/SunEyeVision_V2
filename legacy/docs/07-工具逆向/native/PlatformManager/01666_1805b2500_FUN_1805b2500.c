
void FUN_1805b2500(undefined8 param_1,undefined8 param_2,longlong *param_3)

{
  int iVar1;
  undefined8 *puVar2;
  code *pcVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong lVar6;
  undefined8 *puVar7;
  longlong lVar8;
  longlong lVar9;
  
  lVar8 = 0;
  puVar4 = (undefined8 *)FUN_1805a1a20(param_1,0,0);
  puVar5 = (undefined8 *)FUN_1805a1a20();
  puVar2 = (undefined8 *)*param_3;
  puVar7 = (undefined8 *)*puVar2;
  lVar9 = lVar8;
  do {
    if (puVar7 == puVar2) {
      FUN_1805ae560();
      FUN_1805b1840();
      puVar2 = (undefined8 *)*puVar5;
      *puVar5 = puVar5;
      puVar5[1] = puVar5;
      while (puVar2 != puVar5) {
        puVar7 = (undefined8 *)*puVar2;
        FUN_18059dba0(puVar2 + 2);
        __3_YAXPEAX_Z(puVar2);
        puVar2 = puVar7;
      }
      __3_YAXPEAX_Z(puVar5);
      puVar2 = (undefined8 *)*puVar4;
      *puVar4 = puVar4;
      puVar4[1] = puVar4;
      while (puVar2 != puVar4) {
        puVar7 = (undefined8 *)*puVar2;
        FUN_18059dba0(puVar2 + 2);
        __3_YAXPEAX_Z(puVar2);
        puVar2 = puVar7;
      }
                    /* WARNING: Could not recover jumptable at 0x0001805b26ed. Too many branches */
                    /* WARNING: Treating indirect jump as call */
      __3_YAXPEAX_Z(puVar4);
      return;
    }
    iVar1 = *(int *)(puVar7 + 2);
    if (((iVar1 == 6) || (iVar1 < 3)) || (8 < iVar1)) {
      lVar6 = FUN_1805a3050();
      if (lVar8 == 0x147ae147ae147ad) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        pcVar3 = (code *)swi(3);
        (*pcVar3)();
        return;
      }
      lVar8 = lVar8 + 1;
      puVar5[1] = lVar6;
    }
    else {
      lVar6 = FUN_1805a3050();
      if (lVar9 == 0x147ae147ae147ad) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        pcVar3 = (code *)swi(3);
        (*pcVar3)();
        return;
      }
      lVar9 = lVar9 + 1;
      puVar4[1] = lVar6;
    }
    **(longlong **)(lVar6 + 8) = lVar6;
    puVar7 = (undefined8 *)*puVar7;
  } while( true );
}

