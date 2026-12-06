
undefined8 FUN_180638810(ulonglong param_1,longlong param_2,longlong param_3,longlong *param_4)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  longlong lVar4;
  ulonglong uVar5;
  ulonglong uStackX_8;
  undefined8 in_stack_ffffffffffffffc8;
  undefined4 uVar6;
  ulonglong *puVar7;
  undefined4 uVar8;
  undefined8 uVar9;
  
  uVar6 = (undefined4)((ulonglong)in_stack_ffffffffffffffc8 >> 0x20);
  uVar9 = 0xfffffffffffffffe;
  uStackX_8 = param_1;
  if (param_2 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18057a310();
      FUN_18057a4b0(uVar3,4,&UNK_1807cc748,&UNK_1807e3708,CONCAT44(uVar6,0x1ef6),&UNK_1807e3248,
                    uVar9);
    }
    uVar9 = 0xe0000001;
  }
  else {
    cVar1 = FUN_18057a5b0(2);
    if (cVar1 != '\0') {
      uVar9 = FUN_18057a310();
      FUN_18057a4b0(uVar9,2,&UNK_1807e36e0,&UNK_1807e3708,CONCAT44(uVar6,0x1ef7));
    }
    if ((uRam00000001809767c4 & 1) == 0) {
      uRam00000001809767c4 = uRam00000001809767c4 | 1;
      FUN_1806a07f0();
      FUN_180745c88(&UNK_18075f4b0);
    }
    uVar5 = 0;
    uStackX_8 = uStackX_8 & 0xffffffff00000000;
    puVar7 = &uStackX_8;
    uVar6 = 0;
    iVar2 = (**(code **)(lRam00000001809767d0 + 0x18))(0x1809767d0,1,2,6,0,puVar7);
    uVar8 = (undefined4)((ulonglong)puVar7 >> 0x20);
    if (iVar2 == 0) {
      uVar5 = uStackX_8 & 0xffffffff;
    }
    else {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar9 = FUN_18057a310();
        FUN_18057a4b0(uVar9,4,&UNK_1807eb288,&UNK_1807eb2b8,CONCAT44(uVar6,0x243),
                      CONCAT44(uVar8,iVar2));
      }
    }
    _snprintf(param_2,param_3 + -1,&UNK_1807e36d8,uVar5);
    lVar4 = -1;
    do {
      lVar4 = lVar4 + 1;
    } while (*(char *)(param_2 + lVar4) != '\0');
    *param_4 = lVar4;
    uVar9 = 0;
  }
  return uVar9;
}

