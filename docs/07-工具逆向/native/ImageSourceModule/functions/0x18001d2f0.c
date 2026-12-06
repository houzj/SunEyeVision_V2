// rea decompile_all
// name: CMyAlgorithmManager::ConvertPixelType
// address: 0x18001d2f0
// body: available
// range: 0x18001d2f0-0x18001d385 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: int __cdecl CMyAlgorithmManager::ConvertPixelType(enum
   VisionDesigner::_MVD_PIXEL_FORMAT_,enum eSTEP_TYPE & __ptr64,enum eCHANNEL_TYPE & __ptr64)
   __ptr64 */

int __thiscall
CMyAlgorithmManager::ConvertPixelType
          (CMyAlgorithmManager *this,_MVD_PIXEL_FORMAT_ param_1,eSTEP_TYPE *param_2,
          eCHANNEL_TYPE *param_3)

{
                    /* 0x1d2f0  13
                       ?ConvertPixelType@CMyAlgorithmManager@@QEAAHW4_MVD_PIXEL_FORMAT_@VisionDesigner@@AEAW4eSTEP_TYPE@@AEAW4eCHANNEL_TYPE@@@Z
                        */
  if (300 < (int)param_1) {
    switch(param_1) {
    case 0x12d:
    case 0x12e:
    case 0x12f:
    case 0x130:
    case 0x131:
    case 0x132:
    case 0x133:
    case 0x134:
    case 0x135:
    case 0x136:
    case 0x137:
    case 0x138:
    case 0x139:
    case 0x13a:
    case 0x13b:
    case 0x13c:
    case 0x13d:
    case 0x13e:
    case 0x13f:
      goto switchD_18001d323_caseD_6a;
    default:
switchD_18001d323_caseD_7:
      return -0x1ffffff9;
    }
  }
  if (param_1 != 300) {
    switch(param_1) {
    case 1:
    case 2:
    case 3:
    case 4:
    case 5:
    case 6:
      *param_2 = 1;
      *param_3 = 1;
      return 0;
    default:
      goto switchD_18001d323_caseD_7;
    case 0x6a:
    case 0x6b:
    case 0xc9:
    case 0xcb:
    case 0xce:
      break;
    case 200:
      *param_2 = 2;
      *param_3 = 2;
      return 0;
    }
  }
switchD_18001d323_caseD_6a:
  *param_2 = 2;
  *param_3 = 1;
  return 0;
}

