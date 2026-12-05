// rea decompile_all
// name: FUN_180025f90
// address: 0x180025f90
// body: available
// range: 0x180025f90-0x1800263e4 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


int FUN_180025f90(CAbstractUserModule *param_1,SAVE_MODULE_DATA_PARAM *param_2)

{
  longlong lVar1;
  longlong lVar2;
  char cVar3;
  int iVar4;
  _String_val<std::_Simple_types<char>_> *p_Var5;
  undefined8 uVar6;
  SAVE_MODULE_DATA_PARAM *pSVar7;
  longlong local_40;
  longlong local_28 [2];
  undefined8 local_18;
  
  local_18 = 0xfffffffffffffffe;
  CAbstractUserModule::SaveModuleData(param_1,param_2);
  if (param_2 == (SAVE_MODULE_DATA_PARAM *)0x0) {
    iVar4 = -0x1fffffff;
  }
  else {
    FUN_18001b1e0(local_28,(LPCRITICAL_SECTION)(param_1 + 0x558));
    *(undefined4 *)(param_2 + 0x58488) = 1;
    _snprintf_s((char *)(param_2 + 0x58498),0x104,0x103,"%s","Version");
    *(CAbstractUserModule **)(param_2 + 0x585a0) = param_1 + 0x108;
    local_40 = -1;
    do {
      lVar1 = local_40 + 1;
      lVar2 = local_40 + 0x109;
      local_40 = lVar1;
    } while (param_1[lVar2] != (CAbstractUserModule)0x0);
    *(int *)(param_2 + 0x585a8) = (int)lVar1;
    FUN_180034110((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                  (param_1 + 0xd8));
    iVar4 = FUN_180030470((longlong)param_1,
                          (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)
                          (param_1 + 0xd8),'\x01');
    if (iVar4 == 0) {
      _snprintf_s((char *)(param_2 + 0x585b0),0x104,0x103,"%s","VarData");
      uVar6 = FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)(param_1 + 0xd8));
      *(undefined8 *)(param_2 + 0x586b8) = uVar6;
      uVar6 = FUN_180003ee0((longlong)(param_1 + 0xd8));
      *(int *)(param_2 + 0x586c0) = (int)uVar6;
      *(undefined4 *)(param_2 + 0x58490) = 2;
      pSVar7 = param_2 + 0x58490;
      memcpy_s(param_2 + (longlong)*(int *)pSVar7 * 0x118 + 0x58498,0x104,"DynamicInData",0xe);
      *(undefined4 *)(param_2 + (longlong)*(int *)pSVar7 * 0x118 + 0x585a8) =
           *(undefined4 *)(param_1 + 0x18);
      *(undefined8 *)(param_2 + (longlong)*(int *)pSVar7 * 0x118 + 0x585a0) =
           *(undefined8 *)(param_1 + 0x10);
      *(int *)pSVar7 = *(int *)pSVar7 + 1;
      memcpy_s(param_2 + (longlong)*(int *)pSVar7 * 0x118 + 0x58498,0x104,"DynamicOutData",0xf);
      *(undefined4 *)(param_2 + (longlong)*(int *)pSVar7 * 0x118 + 0x585a8) =
           *(undefined4 *)(param_1 + 0x28);
      *(undefined8 *)(param_2 + (longlong)*(int *)pSVar7 * 0x118 + 0x585a0) =
           *(undefined8 *)(param_1 + 0x20);
      *(int *)pSVar7 = *(int *)pSVar7 + 1;
      if (*(longlong *)(param_2 + 0x61118) == 0) {
        *(code **)(param_2 + 0x61118) = FUN_180025f10;
        *(CAbstractUserModule **)(param_2 + 0x61120) = param_1;
      }
      FUN_18001b230(local_28);
      iVar4 = 0;
    }
    else {
      cVar3 = HSlog_ShouldLog(4);
      if (cVar3 != '\0') {
        p_Var5 = (_String_val<std::_Simple_types<char>_> *)_Immortalize<>();
        uVar6 = FUN_180003ec0(p_Var5);
        HSlog_LogPrint(4,"[%s] [ModuId:%d] [%s@%d] SaveDataToXmlv is error [%x]",uVar6,
                       *(undefined4 *)(param_1 + 0x48),"CVariableModuBase::SaveModuleData",0x561,
                       iVar4);
      }
      FUN_18001b230(local_28);
    }
  }
  return iVar4;
}

