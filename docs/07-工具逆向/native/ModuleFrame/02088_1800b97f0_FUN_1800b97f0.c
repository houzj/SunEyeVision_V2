
undefined8
FUN_1800b97f0(longlong param_1,longlong param_2,void *param_3,int param_4,undefined4 *param_5)

{
  char cVar1;
  longlong lVar2;
  char cVar3;
  undefined8 uVar4;
  char *pcVar5;
  int iVar6;
  char *pcVar7;
  
  lVar2 = *(longlong *)(param_1 + 0x148);
  if (lVar2 == 0) {
    cVar3 = FUN_18001dbc0(4);
    if (cVar3 != '\0') {
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,4,
                    "[%s@%d] Module[%d] ModuleDataCache isn\'t null, SetBinaryDataToCache fail",
                    "CModuleNode::GetBinaryDataFromCache",0x141,*(undefined4 *)(param_1 + 0x2c));
    }
    uVar4 = 0xe0000302;
  }
  else {
    iVar6 = 0;
    if (0 < *(int *)(lVar2 + 0x58490)) {
      do {
        pcVar7 = (char *)(lVar2 + 0x58498 + (longlong)iVar6 * 0x118);
        pcVar5 = pcVar7;
        do {
          cVar3 = *pcVar5;
          cVar1 = pcVar5[param_2 - (longlong)pcVar7];
          if (cVar3 != cVar1) break;
          pcVar5 = pcVar5 + 1;
        } while (cVar1 != '\0');
        if (cVar3 == cVar1) {
          *param_5 = *(undefined4 *)(pcVar7 + 0x110);
          if (param_4 < *(int *)(pcVar7 + 0x110)) {
            return 0xe0000012;
          }
          memcpy_s(param_3,(longlong)param_4,*(void **)(pcVar7 + 0x108),
                   (longlong)*(int *)(pcVar7 + 0x110));
          return 0;
        }
        iVar6 = iVar6 + 1;
      } while (iVar6 < *(int *)(lVar2 + 0x58490));
    }
    uVar4 = 0xe0000001;
  }
  return uVar4;
}

