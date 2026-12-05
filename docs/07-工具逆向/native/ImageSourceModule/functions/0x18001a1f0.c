// rea decompile_all
// name: CMyAlgorithmManager::GetAllParamList
// address: 0x18001a1f0
// body: available
// range: 0x18001a1f0-0x18001a207 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: virtual int __cdecl CMyAlgorithmManager::GetAllParamList(struct PARAM_VALUE_INFO_LIST *
   __ptr64) __ptr64 */

int __thiscall
CMyAlgorithmManager::GetAllParamList(CMyAlgorithmManager *this,PARAM_VALUE_INFO_LIST *param_1)

{
  int iVar1;
  
                    /* 0x1a1f0  20
                       ?GetAllParamList@CMyAlgorithmManager@@UEAAHPEAUPARAM_VALUE_INFO_LIST@@@Z */
                    /* WARNING: Could not recover jumptable at 0x00018001a201. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  iVar1 = VM_M_GetCurrentConfigByFile
                    (*(undefined8 *)(this + 8),"ImageSourceModuleAlgorithm.xml",param_1,0);
  return iVar1;
}

