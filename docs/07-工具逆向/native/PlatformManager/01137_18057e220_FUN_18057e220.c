
int FUN_18057e220(undefined8 param_1,longlong param_2,undefined4 *param_3)

{
  undefined4 uVar1;
  uint uVar2;
  int iVar3;
  undefined4 uVar4;
  longlong lVar5;
  int iVar6;
  
  if (param_2 != 0) {
    uVar4 = 0;
    lVar5 = _wfopen(param_1,&UNK_1807c96fc);
    uVar1 = 0;
    if (lVar5 == 0) {
      iVar6 = -0x1ffffdfc;
    }
    else {
      do {
        uVar4 = uVar1;
        iVar6 = 0;
        uVar2 = fread(param_2,1,0x40000,lVar5);
        if (uVar2 < 0x40000) {
          iVar3 = feof(lVar5);
          iVar6 = 0;
          if (iVar3 == 0) {
            iVar6 = -0x1ffffdfc;
          }
        }
        if (uVar2 != 0) {
          uVar4 = func_0x0001807399c0(uVar4,param_2,uVar2);
        }
      } while ((iVar6 == 0) && (uVar1 = uVar4, uVar2 != 0));
      fclose(lVar5);
    }
    *param_3 = uVar4;
    return iVar6;
  }
  return -0x1fffffff;
}

