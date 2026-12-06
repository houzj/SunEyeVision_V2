
undefined8 FUN_1805da730(longlong param_1,undefined8 param_2)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  char cVar4;
  longlong *plVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  int aiStackX_8 [2];
  ulonglong in_stack_ffffffffffffff48;
  undefined4 uVar9;
  undefined8 *puStack_a8;
  undefined8 uStack_a0;
  undefined8 uStack_98;
  undefined8 uStack_90;
  undefined8 uStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined1 auStack_50 [8];
  undefined1 auStack_48 [48];
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_a0 = 0;
  puStack_a8 = (undefined8 *)FUN_18058c5d0(param_1,0,0);
  FUN_180699da0(param_1 + 0x7d490,&puStack_a8);
  puVar8 = puStack_a8;
  puVar7 = (undefined8 *)*puStack_a8;
  do {
    if (puVar7 == puVar8) {
code_r0x0001805da8c0:
      puVar7 = (undefined8 *)*puVar8;
      *puVar8 = puVar8;
      puVar8[1] = puVar8;
      if (puVar7 != puVar8) {
        do {
          puVar3 = (undefined8 *)*puVar7;
          plVar5 = (longlong *)puVar7[3];
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar5 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            puVar8 = puStack_a8;
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar2 = (int *)((longlong)plVar5 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              puVar8 = puStack_a8;
              if (*piVar2 == 0) {
                (**(code **)(*plVar5 + 8))(plVar5);
                puVar8 = puStack_a8;
              }
            }
          }
          __3_YAXPEAX_Z(puVar7);
          puVar7 = puVar3;
        } while (puVar3 != puVar8);
      }
      __3_YAXPEAX_Z(puVar8);
      return 0;
    }
    if (((longlong *)puVar7[2] != (longlong *)0x0) &&
       (aiStackX_8[0] = (**(code **)(*(longlong *)puVar7[2] + 0x58))(),
       aiStackX_8[0] - 20000U < 1000)) {
      uStack_98 = 0;
      uStack_90 = 0;
      uStack_98 = FUN_1805a50c0();
      uStack_88 = 0;
      uStack_80 = 0;
      uStack_88 = FUN_1805a50c0();
      uStack_78 = 0;
      uStack_70 = 0;
      uStack_78 = FUN_1805a50c0();
      in_stack_ffffffffffffff48 = in_stack_ffffffffffffff48 & 0xffffffff00000000;
      plVar5 = (longlong *)
               func_0x00018074661c(puVar7[2],0,0x18085b4c0,0x18085b458,in_stack_ffffffffffffff48);
      uVar9 = (undefined4)(in_stack_ffffffffffffff48 >> 0x20);
      if (plVar5 == (longlong *)0x0) {
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 != '\0') {
          uVar6 = FUN_18057a310();
          FUN_18057a4b0(uVar6,4,&UNK_1807d6a28,&UNK_1807d6a68,CONCAT44(uVar9,0xb18));
        }
        FUN_1805a4e40(&uStack_98);
        goto code_r0x0001805da8c0;
      }
      (**(code **)(*plVar5 + 0x168))(plVar5,1000,&uStack_98,0);
      uVar6 = FUN_1805fb900(auStack_50,aiStackX_8);
      in_stack_ffffffffffffff48 = FUN_1805a4f80(param_2,uVar6);
      FUN_1805d2c60(param_2);
      FUN_1805a4e40(auStack_48);
      FUN_1805a4e40(&uStack_98);
    }
    puVar7 = (undefined8 *)*puVar7;
  } while( true );
}

