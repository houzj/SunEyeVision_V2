
undefined8 FUN_1805a8fe0(void)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  char cVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined *puVar6;
  undefined4 uVar7;
  undefined8 *puStack_20;
  undefined8 *puStack_18;
  undefined8 uStack_10;
  
  puStack_20 = (undefined8 *)0x0;
  puStack_18 = (undefined8 *)0x0;
  uStack_10 = 0;
  FUN_1805a7df0(0,&puStack_20);
  puVar2 = puStack_18;
  puVar1 = puStack_20;
  puVar5 = puStack_20;
  do {
    if (puVar5 == puVar2) {
      uVar4 = 0;
code_r0x0001805a9121:
      if (puVar1 != (undefined8 *)0x0) {
        __3_YAXPEAX_Z(puVar1);
      }
      return uVar4;
    }
    cVar3 = (**(code **)(*(longlong *)*puVar5 + 0x48))();
    if (cVar3 != '\0') {
      cVar3 = FUN_18057a5b0(2);
      if (cVar3 != '\0') {
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          uRam0000000180879368 = 0;
          uRam0000000180879370 = 0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        uVar7 = 599;
        puVar6 = &UNK_1807ce518;
        uVar4 = 0x180879360;
code_r0x0001805a910a:
        FUN_18057a4b0(uVar4,2,puVar6,&UNK_1807ce4f0,uVar7);
      }
code_r0x0001805a911b:
      uVar4 = 1;
      goto code_r0x0001805a9121;
    }
    cVar3 = (**(code **)(*(longlong *)*puVar5 + 0x40))();
    if (cVar3 != '\0') {
      cVar3 = FUN_18057a5b0(2);
      if (cVar3 != '\0') {
        uVar4 = FUN_18057a310();
        uVar7 = 0x25d;
        puVar6 = &UNK_1807ce5c0;
        goto code_r0x0001805a910a;
      }
      goto code_r0x0001805a911b;
    }
    puVar5 = puVar5 + 1;
  } while( true );
}

